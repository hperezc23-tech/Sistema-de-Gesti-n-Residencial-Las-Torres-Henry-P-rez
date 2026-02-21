
namespace SistemaResidencialLasTorres
{
    internal class ComplejoResidencial
    {
        private Residente[,,] complejo = new Residente[2, 10, 4];

        public (int, int, int) SolicitarUbicacion()
        {
            int torre = LeerEntero("Torre (1=A, 2=B): ", 1, 2) - 1;
            int nivel = LeerEntero("Nivel (1-10): ", 1, 10) - 1;
            int apto = LeerEntero("Apartamento (1-4): ", 1, 4) - 1;
            return (torre, nivel, apto);
        }

        private int LeerEntero(string prompt, int min, int max)
        {
            int valor;
            do
            {
                Console.Write(prompt);
                var entrada = Console.ReadLine();
                if (!int.TryParse(entrada, out valor) || valor < min || valor > max)
                {
                    Console.WriteLine($"Entrada inválida. Introduzca un número entre {min} y {max}.");
                    continue;
                }
                return valor;
            } while (true);
        }

        public void Registrar()
        {
            var (t, n, a) = SolicitarUbicacion();

            if (complejo[t, n, a] != null)
            {
                Console.WriteLine("Apartamento ya ocupado.");
                return;
            }

            Residente r = new Residente();

            Console.Write("Nombres: ");
            r.Nombres = Console.ReadLine();
            Console.Write("Apellidos: ");
            r.Apellidos = Console.ReadLine();
            Console.Write("CUI: ");
            r.CUI = Console.ReadLine();
            Console.Write("Teléfono: ");
            r.Telefono = Console.ReadLine();
            Console.Write("Celular: ");
            r.Celular = Console.ReadLine();
            Console.Write("Sexo: ");
            r.Sexo = Console.ReadLine();
            Console.Write("Tipo (Propietario/Residente/Airbnb): ");
            r.TipoOcupacion = Console.ReadLine();

            complejo[t, n, a] = r;
            Console.WriteLine("Registro exitoso.");
        }

        public void Consultar()
        {
            var (t, n, a) = SolicitarUbicacion();

            if (complejo[t, n, a] == null)
                Console.WriteLine("Apartamento vacío.");
            else
                complejo[t, n, a].MostrarDatos();
        }

        public void BuscarPorNombreApellido()
        {
            Console.Write("Ingrese nombre o apellido a buscar: ");
            string termino = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(termino))
            {
                Console.WriteLine("Término vacío.");
                return;
            }

            termino = termino.Trim().ToLower();
            bool encontrado = false;

            for (int t = 0; t < 2; t++)
            {
                for (int n = 0; n < 10; n++)
                {
                    for (int a = 0; a < 4; a++)
                    {
                        var r = complejo[t, n, a];
                        if (r != null)
                        {
                            if ((r.Nombres ?? "").ToLower().Contains(termino) || (r.Apellidos ?? "").ToLower().Contains(termino))
                            {
                                Console.WriteLine($"Torre: {(t==0?"A":"B")}, Nivel: {n+1}, Apt: {a+1}");
                                r.MostrarDatos();
                                Console.WriteLine("------------------------");
                                encontrado = true;
                            }
                        }
                    }
                }
            }

            if (!encontrado)
                Console.WriteLine("No se encontraron coincidencias.");
        }

        public void ListarPorTipo()
        {
            Console.Write("Ingrese tipo a listar (Propietario/Residente/Airbnb): ");
            string tipo = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(tipo))
            {
                Console.WriteLine("Tipo vacío.");
                return;
            }

            tipo = tipo.Trim().ToLower();
            bool alguno = false;

            for (int t = 0; t < 2; t++)
            for (int n = 0; n < 10; n++)
            for (int a = 0; a < 4; a++)
            {
                var r = complejo[t, n, a];
                if (r != null && (r.TipoOcupacion ?? "").ToLower() == tipo)
                {
                    Console.WriteLine($"Torre: {(t==0?"A":"B")}, Nivel: {n+1}, Apt: {a+1}");
                    r.MostrarDatos();
                    Console.WriteLine("------------------------");
                    alguno = true;
                }
            }

            if (!alguno)
                Console.WriteLine("No hay apartamentos con ese tipo de ocupación.");
        }

        public void Reporte()
        {
            int ocupados = 0;
            int total = 2 * 10 * 4;

            for (int t = 0; t < 2; t++)
                for (int n = 0; n < 10; n++)
                    for (int a = 0; a < 4; a++)
                        if (complejo[t, n, a] != null)
                            ocupados++;

            int vacios = total - ocupados;
            double porcentaje = (ocupados * 100.0) / total;

            Console.WriteLine($"Total apartamentos: {total}");
            Console.WriteLine($"Ocupados: {ocupados}");
            Console.WriteLine($"Vacíos: {vacios}");
            Console.WriteLine($"Porcentaje ocupación: {porcentaje:F2}%");
        }

        public void MoverResidente()
        {
            Console.WriteLine("Origen:");
            var (ot, on, oa) = SolicitarUbicacion();
            if (complejo[ot, on, oa] == null)
            {
                Console.WriteLine("Origen vacío.");
                return;
            }

            Console.WriteLine("Destino:");
            var (dt, dn, da) = SolicitarUbicacion();
            if (complejo[dt, dn, da] != null)
            {
                Console.WriteLine("Destino ya ocupado.");
                return;
            }

            complejo[dt, dn, da] = complejo[ot, on, oa];
            complejo[ot, on, oa] = null;
            Console.WriteLine("Mudanza realizada con éxito.");
        }

        public void HistorialEmergencia()
        {
            var (t, n, a) = SolicitarUbicacion();
            var r = complejo[t, n, a];
            if (r == null)
            {
                Console.WriteLine("Apartamento vacío.");
                return;
            }

            Console.WriteLine($"Teléfono: {r.Telefono}");
            Console.WriteLine($"Celular: {r.Celular}");
        }
    }
}
