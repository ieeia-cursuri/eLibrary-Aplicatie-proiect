namespace ELibrary.Core.Models;

/// <summary>Rezultatul unei returnari: zilele de intarziere si penalitatea, daca exista.</summary>
public record ReturnResult(string InventoryCode, int DaysLate, decimal? Penalty);
