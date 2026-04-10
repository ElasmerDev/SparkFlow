// -----------------------------------------------------------------------------
// File: AppDbContext.cs
// Path: ./src/Server/SparkFlow.Server.Infrastructure/Persistence/AppDbContext.cs
// Summary:
//   Implements the AppDbContext component.
//
// Responsibilities:
//   - Provide the implementation for AppDbContext
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SparkFlow.Server.Domain.Agents;
using SparkFlow.Server.Domain.Farms;
using SparkFlow.Server.Domain.Jobs;
using AgentEntity = SparkFlow.Server.Domain.Agents.Agent;

namespace SparkFlow.Server.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext
{
	public DbSet<AgentEntity> Agents => Set<AgentEntity>();

	public DbSet<Farm> Farms => Set<Farm>();

	public DbSet<FarmGoal> FarmGoals => Set<FarmGoal>();

	public DbSet<FarmSnapshot> FarmSnapshots => Set<FarmSnapshot>();

	public DbSet<AutomationJob> Jobs => Set<AutomationJob>();

	public AppDbContext(DbContextOptions<AppDbContext> options)
		: base(options)
	{
	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		ArgumentNullException.ThrowIfNull(modelBuilder, "modelBuilder");
		EntityTypeBuilder<AgentEntity> entityTypeBuilder = modelBuilder.Entity<AgentEntity>();
		entityTypeBuilder.ToTable("Agents");
		entityTypeBuilder.HasKey((AgentEntity x) => x.AgentId);
		entityTypeBuilder.Property((AgentEntity x) => x.AgentId).ValueGeneratedNever();
		entityTypeBuilder.Property((AgentEntity x) => x.InstallationId).IsRequired();
		entityTypeBuilder.Property((AgentEntity x) => x.MachineFingerprint).IsRequired();
		entityTypeBuilder.Property((AgentEntity x) => x.ProtocolVersion).IsRequired();
		entityTypeBuilder.Property((AgentEntity x) => x.AgentAuthTokenHash).IsRequired(required: false);
		entityTypeBuilder.Property((AgentEntity x) => x.DisplayName).IsRequired();
		entityTypeBuilder.Property((AgentEntity x) => x.HostName).IsRequired();
		entityTypeBuilder.Property((AgentEntity x) => x.CreatedAt).IsRequired();
		entityTypeBuilder.Property((AgentEntity x) => x.LastSeen).IsRequired();
		entityTypeBuilder.Property((AgentEntity x) => x.IsOnline).IsRequired();
		entityTypeBuilder.Property((AgentEntity x) => x.AdminState).HasConversion<string>().IsRequired();
		entityTypeBuilder.Property((AgentEntity x) => x.TrustState).HasConversion<string>().IsRequired();
		entityTypeBuilder.Property((AgentEntity x) => x.RuntimeState).HasConversion<string>().IsRequired();
		entityTypeBuilder.HasIndex((AgentEntity x) => x.AgentAuthTokenHash).IsUnique();
		entityTypeBuilder.HasIndex((AgentEntity x) => new { x.InstallationId, x.MachineFingerprint }).IsUnique();
		EntityTypeBuilder<Farm> entityTypeBuilder3 = modelBuilder.Entity<Farm>();
		entityTypeBuilder3.ToTable("Farms");
		entityTypeBuilder3.HasKey((Farm x) => x.FarmId);
		entityTypeBuilder3.Property((Farm x) => x.FarmId).ValueGeneratedNever();
		entityTypeBuilder3.Property((Farm x) => x.AgentId).IsRequired();
		entityTypeBuilder3.Property((Farm x) => x.ProfileId).IsRequired();
		entityTypeBuilder3.Property((Farm x) => x.GameId).IsRequired();
		entityTypeBuilder3.Property((Farm x) => x.DisplayName).IsRequired();
		entityTypeBuilder3.Property((Farm x) => x.Status).HasConversion<string>().IsRequired();
		entityTypeBuilder3.Property((Farm x) => x.CreatedAtUtc).IsRequired();
		entityTypeBuilder3.Property((Farm x) => x.UpdatedAtUtc).IsRequired();
		entityTypeBuilder3.Property((Farm x) => x.LastStartedAtUtc).IsRequired(required: false);
		entityTypeBuilder3.Property((Farm x) => x.LastStoppedAtUtc).IsRequired(required: false);
		entityTypeBuilder3.Property((Farm x) => x.LastProgressAtUtc).IsRequired(required: false);
		entityTypeBuilder3.Property((Farm x) => x.LastError).IsRequired(required: false);
		entityTypeBuilder3.HasIndex((Farm x) => x.AgentId);
		entityTypeBuilder3.HasIndex((Farm x) => x.Status);
		entityTypeBuilder3.HasIndex((Farm x) => new { x.AgentId, x.ProfileId }).IsUnique();
		EntityTypeBuilder<FarmGoal> entityTypeBuilder4 = modelBuilder.Entity<FarmGoal>();
		entityTypeBuilder4.ToTable("FarmGoals");
		entityTypeBuilder4.HasKey((FarmGoal x) => x.FarmGoalId);
		entityTypeBuilder4.Property((FarmGoal x) => x.FarmGoalId).ValueGeneratedNever();
		entityTypeBuilder4.Property((FarmGoal x) => x.FarmId).IsRequired();
		entityTypeBuilder4.Property((FarmGoal x) => x.Kind).HasConversion<string>().IsRequired();
		entityTypeBuilder4.Property((FarmGoal x) => x.ParametersJson).IsRequired();
		entityTypeBuilder4.Property((FarmGoal x) => x.Priority).IsRequired();
		entityTypeBuilder4.Property((FarmGoal x) => x.Status).HasConversion<string>().IsRequired();
		entityTypeBuilder4.Property((FarmGoal x) => x.CreatedAtUtc).IsRequired();
		entityTypeBuilder4.Property((FarmGoal x) => x.UpdatedAtUtc).IsRequired();
		entityTypeBuilder4.HasIndex((FarmGoal x) => x.FarmId);
		entityTypeBuilder4.HasIndex((FarmGoal x) => new { x.FarmId, x.Status });
		EntityTypeBuilder<FarmSnapshot> entityTypeBuilder5 = modelBuilder.Entity<FarmSnapshot>();
		entityTypeBuilder5.ToTable("FarmSnapshots");
		entityTypeBuilder5.HasKey((FarmSnapshot x) => x.FarmSnapshotId);
		entityTypeBuilder5.Property((FarmSnapshot x) => x.FarmSnapshotId).ValueGeneratedNever();
		entityTypeBuilder5.Property((FarmSnapshot x) => x.FarmId).IsRequired();
		entityTypeBuilder5.Property((FarmSnapshot x) => x.CastleLevel).IsRequired(required: false);
		entityTypeBuilder5.Property((FarmSnapshot x) => x.Food).IsRequired(required: false);
		entityTypeBuilder5.Property((FarmSnapshot x) => x.Wood).IsRequired(required: false);
		entityTypeBuilder5.Property((FarmSnapshot x) => x.Stone).IsRequired(required: false);
		entityTypeBuilder5.Property((FarmSnapshot x) => x.Gold).IsRequired(required: false);
		entityTypeBuilder5.Property((FarmSnapshot x) => x.TroopCount).IsRequired(required: false);
		entityTypeBuilder5.Property((FarmSnapshot x) => x.ScreenState).IsRequired(required: false);
		entityTypeBuilder5.Property((FarmSnapshot x) => x.TutorialActive).IsRequired();
		entityTypeBuilder5.Property((FarmSnapshot x) => x.RawStateJson).IsRequired();
		entityTypeBuilder5.Property((FarmSnapshot x) => x.CapturedAtUtc).IsRequired();
		entityTypeBuilder5.HasIndex((FarmSnapshot x) => x.FarmId);
		entityTypeBuilder5.HasIndex((FarmSnapshot x) => new { x.FarmId, x.CapturedAtUtc });
		EntityTypeBuilder<AutomationJob> entityTypeBuilder2 = modelBuilder.Entity<AutomationJob>();
		entityTypeBuilder2.ToTable("Jobs");
		entityTypeBuilder2.HasKey((AutomationJob x) => x.JobId);
		entityTypeBuilder2.Property((AutomationJob x) => x.JobId).ValueGeneratedNever();
		entityTypeBuilder2.Property((AutomationJob x) => x.TargetAgentId).IsRequired(required: false);
		entityTypeBuilder2.Property((AutomationJob x) => x.AssignedAgentId).IsRequired(required: false);
		entityTypeBuilder2.Property((AutomationJob x) => x.ModuleName).IsRequired();
		entityTypeBuilder2.Property((AutomationJob x) => x.TaskName).IsRequired();
		entityTypeBuilder2.Property((AutomationJob x) => x.PayloadJson).IsRequired();
		entityTypeBuilder2.Property((AutomationJob x) => x.Status).HasConversion<string>().IsRequired();
		entityTypeBuilder2.Property((AutomationJob x) => x.AttemptCount).IsRequired();
		entityTypeBuilder2.Property((AutomationJob x) => x.CreatedAtUtc).IsRequired();
		entityTypeBuilder2.Property((AutomationJob x) => x.AssignedAtUtc).IsRequired(required: false);
		entityTypeBuilder2.Property((AutomationJob x) => x.LeaseExpiresAtUtc).IsRequired(required: false);
		entityTypeBuilder2.Property((AutomationJob x) => x.StartedAtUtc).IsRequired(required: false);
		entityTypeBuilder2.Property((AutomationJob x) => x.CompletedAtUtc).IsRequired(required: false);
		entityTypeBuilder2.Property((AutomationJob x) => x.ErrorMessage).IsRequired(required: false);
		entityTypeBuilder2.Property((AutomationJob x) => x.OutputJson).IsRequired(required: false);
		entityTypeBuilder2.HasIndex((AutomationJob x) => x.Status);
		entityTypeBuilder2.HasIndex((AutomationJob x) => x.TargetAgentId);
		entityTypeBuilder2.HasIndex((AutomationJob x) => x.AssignedAgentId);
		entityTypeBuilder2.HasIndex((AutomationJob x) => x.LeaseExpiresAtUtc);
		base.OnModelCreating(modelBuilder);
	}
}
