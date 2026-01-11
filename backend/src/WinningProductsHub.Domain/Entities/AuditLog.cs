using System;
using System.Text.Json.Nodes;

namespace WinningProductsHub.Domain.Entities;

public class AuditLog : BaseEntity
{
    public Guid ActorUserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string MetadataJson { get; set; } = "{}"; // JSON string
}
