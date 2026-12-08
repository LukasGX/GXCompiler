section .data
    a dq -123456789.12345678

section .text
global main
extern PrintInt
extern PrintDec

main:
    push rbp
    mov rbp, rsp

    movsd xmm0, [rel a]
	call PrintDec

    xor eax, eax

    pop rbp
    ret