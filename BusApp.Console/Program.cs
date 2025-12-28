using BusApp.ConsoleApp;
using BusApp.Infrastructure;
using BusApp.Infrastructure.Models;
using BusApp.Infrastructure.Repositories;
using BusApp.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

var dbPath = "busapp.sqlite";

var options = new DbContextOptionsBuilder<BusAppContext>()
    .UseSqlite(
        "Data Source=C:\\Users\\Kallinberg\\source\\repos\\BusApp.Console\\busapp.sqlite"
    )
    .Options;

using var ctx = new BusAppContext(options);

var repo = new EfRepository<BusModel>(ctx);
var uow = new UnitOfWork(ctx);
var crud = new CrudServiceAsync<BusModel>(repo, uow, ctx);

// Примітиви синхронізації
var statsLock = new object();                           // lock
using var throttle = new SemaphoreSlim(Environment.ProcessorCount); // semaphore
using var startGate = new AutoResetEvent(false);         // AutoResetEvent

_ = Task.Run(async () => { await Task.Delay(200); startGate.Set(); });

Console.WriteLine("Waiting for start signal...");
startGate.WaitOne();
Console.WriteLine("Started.");

int total = 1000;

int minCap = int.MaxValue, maxCap = int.MinValue;
double minMil = double.MaxValue, maxMil = double.MinValue;
decimal minPrice = decimal.MaxValue, maxPrice = decimal.MinValue;

long sumCap = 0;
double sumMil = 0;
decimal sumPrice = 0;

var tasks = Enumerable.Range(0, total).Select(async _ =>
{
    await throttle.WaitAsync();
    try
    {
        var bus = BusFactory.CreateNew();
        await crud.CreateAsync(bus);

        lock (statsLock)
        {
            minCap = Math.Min(minCap, bus.Capacity);
            maxCap = Math.Max(maxCap, bus.Capacity);

            minMil = Math.Min(minMil, bus.MileageKm);
            maxMil = Math.Max(maxMil, bus.MileageKm);

            minPrice = Math.Min(minPrice, bus.PriceUsd);
            maxPrice = Math.Max(maxPrice, bus.PriceUsd);

            sumCap += bus.Capacity;
            sumMil += bus.MileageKm;
            sumPrice += bus.PriceUsd;
        }
    }
    finally
    {
        throttle.Release();
    }
}).ToArray();

await Task.WhenAll(tasks);

// Зберегти в БД
await crud.SaveAsync();

Console.WriteLine();
Console.WriteLine($"Created: {total}");
Console.WriteLine($"Capacity: min={minCap} max={maxCap} avg={(double)sumCap / total:F2}");
Console.WriteLine($"Mileage:  min={minMil:F1} max={maxMil:F1} avg={sumMil / total:F1}");
Console.WriteLine($"Price:    min={minPrice:F2} max={maxPrice:F2} avg={sumPrice / total:F2}");

var page1 = await crud.ReadAllAsync(1, 10);
Console.WriteLine();
Console.WriteLine("Page 1 sample:");
foreach (var b in page1)
    Console.WriteLine($"{b.Uid} | {b.Manufacturer} {b.ModelName} | cap={b.Capacity} | km={b.MileageKm:F1} | ${b.PriceUsd:F2}");
