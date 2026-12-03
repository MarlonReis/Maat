using Xunit;

// Os testes rodam em sequência: a suíte leva menos de um segundo, e assim o Stryker atribui a cobertura
// de cada mutante ao teste certo (com testes em paralelo, a cobertura por teste pode se misturar).
[assembly: CollectionBehavior(DisableTestParallelization = true)]
