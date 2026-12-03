#!/bin/bash

echo "Añadiendo archivos al commit"
git add .

echo "Escribe un mensaje y presiona Enter:"

read commit_message

git commit -m "$commit_message"

echo "Subiendo al repositorio de GitHub..."
git push

echo "Subido con éxito!"
read -p "Presiona Enter para cerrar..."
exit 0
