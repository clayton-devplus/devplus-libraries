using Microsoft.Extensions.Logging;

namespace Devplus.Messaging.Configuration;

public class RabbitMqConfig
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string VHost { get; set; } = "/";
    public ushort GlobalPrefetchCount { get; set; } = 0;
    public bool UseGlobalPrefetch { get; set; } = false;

    /// <summary>
    /// Habilita conexão segura (amqps/TLS) com o RabbitMQ.
    /// Quando true e a porta não for informada, a porta padrão passa a ser 5671.
    /// O certificado do servidor é validado normalmente pelo sistema operacional.
    /// Padrão: false (conexão amqp em texto puro, comportamento atual).
    /// </summary>
    public bool UseTls { get; set; } = false;

    /// <summary>
    /// Quando true, aceita o certificado do servidor RabbitMQ mesmo que ele não seja
    /// confiável pelo sistema operacional (CA interna, auto-assinado ou nome diferente do Host).
    /// A conexão continua criptografada. Só tem efeito com UseTls = true.
    /// Padrão: false (validação normal do certificado).
    /// </summary>
    public bool TlsIgnoreCertificateErrors { get; set; } = false;

    /// <summary>
    /// Nível mínimo de log para a biblioteca de mensageria.
    /// Use LogLevel.Warning ou LogLevel.Error em produção para evitar excesso de logs.
    /// Use LogLevel.None para desabilitar completamente os logs da lib.
    /// Padrão: LogLevel.Information (comportamento atual).
    /// </summary>
    public LogLevel MinimumLogLevel { get; set; } = LogLevel.Information;
}