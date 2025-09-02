// Desafio 1 

DateTime horaInicio = DateTime.Parse("09:30");
DateTime horaFim = DateTime.Parse("12:45");

TimeSpan duracao = horaFim - horaInicio;
Console.WriteLine($"Duração: {duracao.Hours} horas e {duracao.Minutes} minutos");



// Desafio 2 

Console.WriteLine("Digite o valor pago:");
decimal valorDaCompra = 2.50m;
decimal valorPago = Convert.ToDecimal(Console.ReadLine());

if (valorPago < valorDaCompra)
{
    Console.WriteLine("Valor insuficiente. Compra não realizada.");
}
else if (valorPago == valorDaCompra)
{
    Console.WriteLine("Compra realizada com sucesso.");
}
else
{
    decimal troco = valorPago - valorDaCompra;
    Console.WriteLine($"Troco: {troco}");
}


// Desafio 3

// Desenvolvi um sistema em Java para cadastros de usuários. Durante o desenvolvimento desse
// sistemas percebi que as senhas serão salvas diretamente no banco de dados, sem criptografia ou segurança adequada.
// Implemente uma alteração mais segura no código que eu desenvolvi para que as senhas dos usuários
// sejam salvas de forma segura nesse sistema.