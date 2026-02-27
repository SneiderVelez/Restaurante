
namespace RestauranteApp{
    public class Restaurante{
        
        private List<Reserva> listaReservas = new List<Reserva>();

        public Restaurante(){
            listaReservas.Add(new Reserva(){Hora = 19});
            listaReservas.Add(new Reserva(){Hora = 20});
            listaReservas.Add(new Reserva(){Hora = 21});
            listaReservas.Add(new Reserva(){Hora = 22});
            listaReservas.Add(new Reserva(){Hora = 23});
        }

        public bool RegistrarReserva(string nombreCliente, int numeroPersonas, int hora){
            
            foreach (Reserva r in listaReservas){
                if (r.Hora == hora)
                {
                    return false;
                }
            }
                //1-crear objeto
                Reserva miNuevaReserva = new Reserva();

                //2-Rellenar los datos
                miNuevaReserva.NombreCliente = nombreCliente;
                miNuevaReserva.NumeroPersonas = numeroPersonas;
                miNuevaReserva.Hora = hora;

                //3-guardar en la lista definitiva
                listaReservas.Add(miNuevaReserva);

               
            return true;
        }

    }
}