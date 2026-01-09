// See https://aka.ms/new-console-template for more information

/*
   Imagine que você recebeu um CSV ou JSON de 10GB e precisa processar cada linha, validar dados em uma API externa e salvar no banco.
   
   Complexidade: Você não pode carregar tudo na memória (RAM limit). Precisa de processamento paralelo com controle de "backpressure" para não derrubar a API externa.
   
   O que usar: * Dataflow (TPL Dataflow) para criar pipelines de processamento (Buffer -> Transform -> Action).
   
   Channels (System.Threading.Channels) para comunicação eficiente entre threads.
   
   Span<T> e Memory<T> para evitar alocações desnecessárias de memória (Zero-copy).
 
 */



if (args.Length < 1)
{

    Console.WriteLine("Insira o path para o arquivo como argumento");
    Environment.Exit(1);
    
}

using StreamReader reader = new(args[0]);

var text = reader.ReadToEnd();

Console.WriteLine(text);