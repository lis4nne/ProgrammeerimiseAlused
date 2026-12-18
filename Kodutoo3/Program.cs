BaseLogger[] loggers =
{
    new DebugLogger(),
    new ConsoleLogger(),
    new NullLoggerAdapter(new NullLogger())
};

foreach (BaseLogger logger in loggers)
{
    Console.WriteLine(logger.ToString());

    logger.Debug("Silumisteade");
    logger.Info("Informatiivne teade");
    logger.Warning("Hoiatusteade");
    logger.Error("Veateade");

    Console.WriteLine();
}
