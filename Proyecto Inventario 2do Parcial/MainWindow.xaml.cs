// LUIS FELIPE PADILLA ARENAS - 2316668
using System;
using System.Collections.Generic;
using System.Windows;

namespace Proyecto_Inventario_2do_Parcial
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnSimular_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(txtDias.Text, out int dias) ||
                    !int.TryParse(txtInventarioInicial.Text, out int inventarioInicial) ||
                    !int.TryParse(txtR.Text, out int R) ||
                    !int.TryParse(txtQ.Text, out int Q) ||
                    !double.TryParse(txtCostoPerdida.Text, out double costoPerdida) ||
                    !double.TryParse(txtCostoPedido.Text, out double costoPedido) ||
                    !double.TryParse(txtCostoAlmacenamiento.Text, out double costoAlmacenamiento))
                {
                    MessageBox.Show("Por favor, ingrese valores válidos en todos los campos.");
                    return;
                }

                if (costoPerdida <= 0 || costoPedido <= 0 || costoAlmacenamiento <= 0)
                {
                    MessageBox.Show("Los costos deben ser mayores a 0.");
                    return;
                }

                if (inventarioInicial <= 0 || Q <= 0 || R <= 0)
                {
                    MessageBox.Show("El inventario inicial, R y Q deben ser mayores a 0.");
                    return;
                }

                var gclDemanda = new GCL(2678917, 4579991, 1317513, 9824217);
                var gclTiempoEntrega = new GCL(7921083, 6731297, 9021531, 9420811);

                var lista = new List<InventarioDay>();

                int inventario = inventarioInicial;
                int diasRestantesEntrega = -1;

                double sumaCostoInv = 0, sumaCostoPedido = 0, sumaCostoPerdida = 0;

                for (int d = 1; d <= dias; d++)
                {
                    double azar1 = gclDemanda.Siguiente();
                    double azar2 = 0;
                    int pedidoLlega = 0;
                    double costoPedDia = 0;

                    if (diasRestantesEntrega == 0)
                    {
                        inventario += Q;
                        diasRestantesEntrega = -1;
                        pedidoLlega = 1;
                    }

                    if (inventario <= R && diasRestantesEntrega < 0)
                    {
                        costoPedDia = costoPedido;
                        azar2 = gclTiempoEntrega.Siguiente();
                        diasRestantesEntrega = GenerarTiempoEntrega(azar2);
                    }

                    int demanda = GenerarDemanda(azar1);

                    inventario -= demanda;

                    double costoPerdDia = 0;
                    if (inventario < 0)
                    {
                        costoPerdDia = Math.Min(Math.Abs(inventario), 50) * costoPerdida; 
                    }

                    double inventarioFinalCosto = inventario > 0 ? inventario : 0;
                    double costoInv = inventarioFinalCosto * costoAlmacenamiento;

                    if (diasRestantesEntrega > 0)
                        diasRestantesEntrega--;

                    lista.Add(new InventarioDay
                    {
                        Dia = d,
                        Azar1 = azar1,
                        Demanda = demanda,
                        Inventario = inventario,
                        CostoInventario = costoInv,
                        CostoOrdenar = costoPedDia,
                        Azar2 = azar2,
                        LlegaPedido = pedidoLlega,
                        CuentaAtras = diasRestantesEntrega,
                        CostoPrestigio = costoPerdDia
                    });

                    sumaCostoInv += costoInv;
                    sumaCostoPedido += costoPedDia;
                    sumaCostoPerdida += costoPerdDia;
                }

                dgResultados.ItemsSource = lista;

                txtTotales.Text = $"Costo Inv: {sumaCostoInv:N2}\n" +
                                  $"Costo Pedido: {sumaCostoPedido:N2}\n" +
                                  $"Costo Pérdida: {sumaCostoPerdida:N2}\n" +
                                  $"TOTAL: {(sumaCostoInv + sumaCostoPedido + sumaCostoPerdida):N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}\n{ex.StackTrace}");
            }
        }

        private int GenerarDemanda(double r)
        {
            if (r < 0.10) return 25;
            if (r < 0.30) return 26;
            if (r < 0.60) return 27;
            if (r < 0.85) return 28;
            return 29;
        }

        private int GenerarTiempoEntrega(double r)
        {
            if (r < 0.50) return 3;
            if (r < 0.85) return 4;
            return 5;
        }
    }
}