section .data
    i dq 0

section .rodata
    num_2 dq 5

section .text
global _start
extern PrintInt
extern PrintDec
extern PrintBool
extern PrintPrefix
extern CompareStrings

_start:
    jmp .wh_0_o

.wh_0_o:
    mov rax, [rel i]
    mov rbx, [rel num_2]
    cmp rax, rbx
    jge .cnt_1_o
    mov rdi, [rel i]
    call PrintInt
    inc qword [rel i]
    jmp .wh_0_o
.cnt_1_o:
    mov eax, 60
    xor edi, edi
    syscall