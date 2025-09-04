using System.ComponentModel;

namespace LojaApi.Enums
{
    public enum StatusPedido
    {
        [Description("Pendente")]
        Pendente = 1,
        [Description("Processando")]
        Processando = 2,
        [Description("Enviado")]
        Enviado = 3,
        [Description("Entrege")]
        Entrege = 4
    }
}
