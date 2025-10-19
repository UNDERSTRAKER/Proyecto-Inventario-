// LUIS FELIPE PADILLA ARENAS - 2316668

namespace Proyecto_Inventario_2do_Parcial
{
    public class GCL
    {
        private readonly long A;
        private readonly long B;
        private readonly long N;
        private long Xn;

        public GCL(long a, long x0, long b, long n)
        {
            A = a;
            B = b;
            N = n;
            Xn = x0;
        }

        public double Siguiente()
        {
            Xn = (A * Xn + B) % N;
            return (double)Xn / N;
        }
    }
}