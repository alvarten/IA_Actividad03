// BlackboardData.cs
// Estructura generalista clave-valor para almacenar cualquier tipo de dato en la pizarra
// Pseudocódigo: public class BlackboardData | clave: string | tipo: type | valor: object

using System;

[Serializable]
public class BlackboardData
{
    // clave: string
    public string clave;

    // tipo: type
    public Type tipo;

    // valor: object
    public object valor;

    public BlackboardData(string clave, object valor)
    {
        this.clave = clave;
        this.valor = valor;
        // tipo se infiere automáticamente del valor proporcionado
        this.tipo = valor?.GetType();
    }

    // Acceso tipado seguro: evita castings manuales en los expertos
    public T GetValor<T>()
    {
        if (valor is T valorTipado)
            return valorTipado;

        return default;
    }
}