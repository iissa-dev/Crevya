using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Crevya.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAiAndChatEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AiProviderLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProviderName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ModelName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    IsSuccess = table.Column<bool>(type: "boolean", nullable: false),
                    ResponseTimeMs = table.Column<int>(type: "integer", nullable: false),
                    ErrorMessage = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AiProviderLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ChatSessions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    BrandId = table.Column<Guid>(type: "uuid", nullable: true),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    IsPinned = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    IsFavorite = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChatSessions_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChatSessions_Brand_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brand",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "ContentGenerations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChatSessionId = table.Column<Guid>(type: "uuid", nullable: false),
                    BatchId = table.Column<Guid>(type: "uuid", nullable: false),
                    ParentGenerationId = table.Column<Guid>(type: "uuid", nullable: true),
                    ContentType = table.Column<int>(type: "integer", nullable: false),
                    Platform = table.Column<int>(type: "integer", nullable: false),
                    ContentLength = table.Column<int>(type: "integer", nullable: false),
                    ToneOfVoice = table.Column<int>(type: "integer", nullable: false),
                    ContentLanguage = table.Column<int>(type: "integer", nullable: false),
                    RefinementAction = table.Column<int>(type: "integer", nullable: true),
                    UserPrompt = table.Column<string>(type: "text", nullable: false),
                    InputImageUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    GeneratedText = table.Column<string>(type: "text", nullable: false),
                    SuggestedImagePrompt = table.Column<string>(type: "text", nullable: true),
                    ProviderUsed = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ModelUsed = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    ResponseTimeMs = table.Column<int>(type: "integer", nullable: false),
                    Rating = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContentGenerations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContentGenerations_ChatSessions_ChatSessionId",
                        column: x => x.ChatSessionId,
                        principalTable: "ChatSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ContentGenerations_ContentGenerations_ParentGenerationId",
                        column: x => x.ParentGenerationId,
                        principalTable: "ContentGenerations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "GeneratedImages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChatSessionId = table.Column<Guid>(type: "uuid", nullable: false),
                    BatchId = table.Column<Guid>(type: "uuid", nullable: false),
                    ImageUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    PromptUsed = table.Column<string>(type: "text", nullable: false),
                    AspectRatio = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ProviderUsed = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GeneratedImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GeneratedImages_ChatSessions_ChatSessionId",
                        column: x => x.ChatSessionId,
                        principalTable: "ChatSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AiProviderLogs_IsSuccess",
                table: "AiProviderLogs",
                column: "IsSuccess");

            migrationBuilder.CreateIndex(
                name: "IX_AiProviderLogs_ProviderName_CreatedAt",
                table: "AiProviderLogs",
                columns: new[] { "ProviderName", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ChatSessions_BrandId",
                table: "ChatSessions",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatSessions_UserId_IsPinned_CreatedAt",
                table: "ChatSessions",
                columns: new[] { "UserId", "IsPinned", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ContentGenerations_BatchId",
                table: "ContentGenerations",
                column: "BatchId");

            migrationBuilder.CreateIndex(
                name: "IX_ContentGenerations_ChatSessionId_CreatedAt",
                table: "ContentGenerations",
                columns: new[] { "ChatSessionId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ContentGenerations_ParentGenerationId",
                table: "ContentGenerations",
                column: "ParentGenerationId");

            migrationBuilder.CreateIndex(
                name: "IX_GeneratedImages_BatchId",
                table: "GeneratedImages",
                column: "BatchId");

            migrationBuilder.CreateIndex(
                name: "IX_GeneratedImages_ChatSessionId_CreatedAt",
                table: "GeneratedImages",
                columns: new[] { "ChatSessionId", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AiProviderLogs");

            migrationBuilder.DropTable(
                name: "ContentGenerations");

            migrationBuilder.DropTable(
                name: "GeneratedImages");

            migrationBuilder.DropTable(
                name: "ChatSessions");
        }
    }
}
