algoritmo "contagens"
var
 vetor: vetor[1..20] de inteiro
 i, pares, impares, maior50, menor7: inteiro
inicio
 pares <- 0
 impares <- 0
 maior50 <- 0
 menor7 <- 0
 para i de 1 ate 20 faca
 leia(vetor[i])
 se vetor[i] mod 2 = 0 entao
 pares <- pares + 1
 senao
 impares <- impares + 1
 fimse
 se vetor[i] > 50 entao
 maior50 <- maior50 + 1
 fimse
 se vetor[i] < 7 entao
 menor7 <- menor7 + 1
 fimse
 fimpara
 escreval("Pares: ", pares)
 escreval("Ímpares: ", impares)
 escreval("Maiores que 50: ", maior50)
 escreval("Menores que 7: ", menor7)
fimalgoritmo