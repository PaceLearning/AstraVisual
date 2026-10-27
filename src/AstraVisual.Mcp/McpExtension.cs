using Microsoft.Extensions.DependencyInjection;

namespace AstraVisual.Mcp;

/// <summary>
/// Adds the AstraVisual tools to an app's MCP server. The app chooses how the server is reached, such as over HTTP or
/// standard input and output, and registers an <see cref="IBoardStore"/> saying where its boards live.
/// </summary>
public static class McpExtension
{
    extension(IMcpServerBuilder builder)
    {
        /// <summary>
        /// Adds the tools that read the guide, list, read, outline, check, lint and save the app's boards and find free
        /// room on them.
        /// </summary>
        public IMcpServerBuilder WithAstraVisualTools()
        {
            return builder.WithTools<BoardTools>();
        }
    }
}
