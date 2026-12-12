#!/usr/bin/env python3
"""Comprueba la cobertura de líneas por proyecto a partir de los coverage.cobertura.xml de coverlet.

Une todos los archivos encontrados (pruebas unitarias y de integración): una línea cuenta como
cubierta si alguna ejecución la recorrió. Sale con código 1 si un proyecto queda por debajo del mínimo.

Uso:
    python backend/scripts/verificar_cobertura.py TestResults --minimo ScrumMate.Application=70
"""
import argparse
import sys
import xml.etree.ElementTree as ET
from collections import defaultdict
from pathlib import Path


def leer_lineas(carpeta: Path) -> dict[str, dict[tuple[str, int], bool]]:
    lineas: dict[str, dict[tuple[str, int], bool]] = defaultdict(dict)
    archivos = sorted(carpeta.rglob("coverage.cobertura.xml"))
    if not archivos:
        sys.exit(f"No se encontró ningún coverage.cobertura.xml en {carpeta}")
    for archivo in archivos:
        raiz = ET.parse(archivo).getroot()
        for paquete in raiz.iter("package"):
            nombre = paquete.get("name", "")
            for clase in paquete.iter("class"):
                fuente = clase.get("filename", "")
                for linea in clase.iter("line"):
                    clave = (fuente, int(linea.get("number", "0")))
                    cubierta = int(linea.get("hits", "0")) > 0
                    lineas[nombre][clave] = lineas[nombre].get(clave, False) or cubierta
    print(f"Archivos de cobertura leídos: {len(archivos)}")
    return lineas


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("carpeta", type=Path, help="Carpeta con los resultados (por ejemplo TestResults)")
    parser.add_argument("--minimo", action="append", default=[], metavar="PROYECTO=PORCENTAJE",
                        help="Mínimo de líneas cubiertas para un proyecto. Se puede repetir.")
    args = parser.parse_args()

    minimos = {}
    for regla in args.minimo:
        proyecto, _, porcentaje = regla.partition("=")
        minimos[proyecto] = float(porcentaje)

    lineas = leer_lineas(args.carpeta)
    fallos = []
    print(f"{'Proyecto':<28}{'Líneas':>14}{'Cobertura':>11}{'Mínimo':>9}")
    for proyecto in sorted(lineas):
        total = len(lineas[proyecto])
        cubiertas = sum(lineas[proyecto].values())
        porcentaje = 100 * cubiertas / total if total else 100.0
        minimo = minimos.get(proyecto)
        marca = "" if minimo is None else ("  OK" if porcentaje >= minimo else "  POR DEBAJO")
        texto_minimo = "-" if minimo is None else f"{minimo:.0f}%"
        print(f"{proyecto:<28}{cubiertas:>6} / {total:<6}{porcentaje:>10.1f}%{texto_minimo:>9}{marca}")
        if minimo is not None and porcentaje < minimo:
            fallos.append(proyecto)

    for proyecto in minimos:
        if proyecto not in lineas:
            print(f"No hay datos de cobertura para {proyecto}.")
            fallos.append(proyecto)

    if fallos:
        print(f"Cobertura insuficiente en: {', '.join(fallos)}")
        return 1
    return 0


if __name__ == "__main__":
    sys.exit(main())
