using MaquinaCafe;


Cafetera cafetera = new Cafetera(50);
Vaso vasosPequenos = new Vaso(5, 3);   // 5 vasos pequeños, de 3 Oz
Vaso vasosMedianos = new Vaso(5, 5);   // 5 vasos medianos de 5 Oz
Vaso vasosGrandes = new Vaso(5, 7);    // 5 vasos grandes de 7 Oz

Azucarero azucarero = new Azucarero(20);

MaquinaDeCafe maquina = new MaquinaDeCafe();

maquina.setCafetera(cafetera);
maquina.setVasosPequeno(vasosPequenos);
maquina.setVasosMediano(vasosMedianos);
maquina.setVasosGrande(vasosGrandes);
maquina.setAzucarero(azucarero);


Console.WriteLine("=== MÁQUINA DE CAFÉ ===");

Console.WriteLine("Tamaños disponibles: pequeno, mediano, grande");
Console.Write("Seleccione el tamaño: ");
string? tamano = Console.ReadLine();

Console.Write("Cantidad de cucharadas de azúcar: ");
if (!int.TryParse(Console.ReadLine(), out int azucar))
{
    Console.WriteLine("Debe ingresar un número válido.");
    return;


}


Vaso? vaso = maquina.getTipoDeVaso(tamano ?? "");
if (vaso == null)

{

    Console.WriteLine("Error: no existe el tamaño de vaso seleccionado.");
    
    return;
}


string resultado = maquina.getVasoDeCafe(vaso, 1, azucar);
Console.WriteLine($"Resultado: {resultado}");