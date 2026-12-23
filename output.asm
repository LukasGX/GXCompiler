section .data
    v_i dq 0
	cnt_v_abc equ 2
	v_abc dq 1, 0
	tmp_0 dq 0

section .rodata
    

section .text
global _start
extern PrintInt
extern PrintDec
extern PrintBool
extern PrintPrefix
extern CompareStrings
extern PowInt
extern PowDec
extern IndexOutOfRange

_start:
    mov rcx, [rel v_i]
	cmp rcx, cnt_v_abc
	jae IndexOutOfRange
	lea rbx, [rel v_abc]
	mov rax, [rbx + rcx*8]
	mov [rel tmp_0], rax
	movzx rdi, byte [rel tmp_0]
	call PrintBool
	mov eax, 60
	xor edi, edi
	syscall

