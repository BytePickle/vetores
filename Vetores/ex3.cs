algoritmo "buscar_numero"
var
 vetor: vetor[1..8] de inteiro
 i, valor: inteiro
 achou: logico
inicio
 achou <- falso
 para i de 1 ate 8 faca
 escreva("Digite um número: ")
 leia(vetor[i])
 fimpara
 escreva("Digite um valor para buscar: ")
 leia(valor)
 para i de 1 ate 8 faca
 se vetor[i] = valor entao
 escreval("Encontrado na posição: ", i)
 achou <- verdadeiro
 fimse
 fimpara
 se nao achou entao
 escreval("O número não se encontra no vetor")
 fimse
fimalgoritmo