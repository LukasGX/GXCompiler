section .data
    v_i dq 1
	v_k dq 2

section .rodata
    

section .text
global _start
extern PrintStr
extern PrintInt
extern PrintDec
extern PrintBool
extern PrintPrefix
extern CompareStrings
extern Concat
extern PowInt
extern PowDec
extern DivInt
extern DivDec
extern IndexOutOfRange
extern IntegerOverflow
extern CheckDec
extern DecToInt

_start:
    mov rax, [rel v_i]
	mov rcx, 0
	cmp rax, rcx
	je .cs_1_o
	jmp .cnt_0_o

.cs_1_o:
    jmp .cnt_0_o
.cnt_0_o:
    mov eax, 60
    xor edi, edi
    syscall