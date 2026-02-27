using RestauranteApp;

string nombreCliente = "";
int numeroPersonas = 1;
int hora = 0;

Restaurante miRestaurante = new Restaurante();

while(true)
{

    Console.WriteLine("Hola, ¿Cual es tu nombre?");
    nombreCliente = Console.ReadLine() ?? "";

    Console.WriteLine($"Hola {nombreCliente}, ¿Para cuantas personas es la reserva?");
    numeroPersonas = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine("Para que hora quiere hacer la reserva?, recuerde que se expresa en hora militar, ejemplo: 15");
    hora = Convert.ToInt32(Console.ReadLine());

    bool resultado = miRestaurante.RegistrarReserva(nombreCliente, numeroPersonas, hora);   

    if (resultado == true)
    {
         Console.WriteLine($"Reserva guardada exitosamente {nombreCliente} para {numeroPersonas} personas a las {hora}:00");
    }
    else
    {
        Console.WriteLine("Reserva fallida, ya hay una reserva a esa hora");
    }

}



