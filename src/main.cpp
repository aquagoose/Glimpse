import Glimpse;

int main(int argc, char* argv[])
{
    gmp::Logger logger;
    logger.Log(gmp::LogSeverity::Trace, "Hello!");
    
    gmp::Glimpse glimpse;
    return 0;
}