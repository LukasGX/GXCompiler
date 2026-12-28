section .data
    v_language dq tl_0
	len_v_language dq len_tl_0
	v_year dq 2026
	v_version dq 0.5
	v_stable db 0
	v_greeting dq 0
	len_v_greeting dq 0
	v_whole dq 0
	v_exact dq 0
	v_n dq 10
	v_d dq 0
	cnt_v_names equ 3
	v_names dq tl_12, tl_13, tl_14
	len_v_names dq len_tl_12, len_tl_13, len_tl_14
	cnt_v_scores equ 3
	v_scores dq 82, 45, 0
	cnt_v_weights equ 3
	v_weights dq 0.5, 1.0, 0
	cnt_v_passed equ 3
	v_passed dq 0, 0, 1
	tmp_18 dq 0
	tmp_20 dq 0
	cnt_v_empty equ 0
	v_empty:
	v_last dq 2
	tmp_21 dq 0
	len_tmp_21 dq 0
	tmp_22 dq 0
	len_tmp_22 dq 0
	tmp_24 dq 0
	len_tmp_24 dq 0
	tmp_25 dq 0
	tmp_26 dq 0
	tmp_27 dq 0
	tmp_28 dq 0
	tmp_31 dq 0
	tmp_38 dq 0
	len_tmp_38 dq 0
	tmp_39 dq 0
	len_tmp_39 dq 0
	tmp_42 dq 0
	tmp_45 dq 0
	tmp_48 dq 0
	rp_i_82 dq 0
	v_i dq 0
	v_stars dq tl_84
	len_v_stars dq len_tl_84
	rp_i_85 dq 0
	v_row dq 0
	rp_c_87 dq 0
	rp_i_87 dq 0
	v_column dq 0
	rp_i_92 dq 0
	v_i@2 dq 0
	it_i_96 dq 0
	v_e dq 0
	len_v_e dq 0
	it_i_98 dq 0
	v_e@2 dq 0
	v_sum dq 0
	it_i_101 dq 0
	v_score dq 0
	v_countdown dq 6
	tmp_113 dq 0
	len_tmp_113 dq 0
	tmp_115 dq 0
	len_tmp_115 dq 0

section .rodata
    tl_0 db `GXCode`
	len_tl_0 equ $ - tl_0
	lit_1 db `== Variables ==`
	len_lit_1 equ $ - lit_1
	lit_2 db `shout adds a prefix`
	len_lit_2 equ $ - lit_2
	lit_3 db `Hello, `
	len_lit_3 equ $ - lit_3
	lit_4 db `!`
	len_lit_4 equ $ - lit_4
	lit_5 db `Escapes:\ttab, \"quotes\", back\\slash\nand a second line`
	len_lit_5 equ $ - lit_5
	lit_6 db `== Arithmetic ==`
	len_lit_6 equ $ - lit_6
	num_7 dq 7.0
	num_8 dq 2.0
	num_9 dq 2.0
	num_10 dq 1.0
	lit_11 db `== Arrays ==`
	len_lit_11 equ $ - lit_11
	tl_12 db `Ada`
	len_tl_12 equ $ - tl_12
	tl_13 db `Alan`
	len_tl_13 equ $ - tl_13
	tl_14 db `Grace`
	len_tl_14 equ $ - tl_14
	num_15 dq 1.0
	num_16 dq 4.0
	lit_23 db ` and `
	len_lit_23 equ $ - lit_23
	lit_29 db `== Logic ==`
	len_lit_29 equ $ - lit_29
	num_34 dq 3.5
	lit_37 db `GXCode`
	len_lit_37 equ $ - lit_37
	lit_46 db `excellent`
	len_lit_46 equ $ - lit_46
	lit_49 db `passed`
	len_lit_49 equ $ - lit_49
	lit_51 db `failed`
	len_lit_51 equ $ - lit_51
	lit_52 db `== Switch ==`
	len_lit_52 equ $ - lit_52
	lit_55 db `GXCode`
	len_lit_55 equ $ - lit_55
	lit_56 db `str case`
	len_lit_56 equ $ - lit_56
	lit_58 db `unknown language`
	len_lit_58 equ $ - lit_58
	lit_61 db `negative three`
	len_lit_61 equ $ - lit_61
	lit_63 db `int case`
	len_lit_63 equ $ - lit_63
	num_66 dq 1.0
	lit_67 db `first release`
	len_lit_67 equ $ - lit_67
	num_69 dq 0.5
	lit_70 db `dec case`
	len_lit_70 equ $ - lit_70
	lit_73 db `stable`
	len_lit_73 equ $ - lit_73
	lit_75 db `bool case`
	len_lit_75 equ $ - lit_75
	lit_78 db `last century`
	len_lit_78 equ $ - lit_78
	lit_80 db `default case`
	len_lit_80 equ $ - lit_80
	lit_81 db `== Repeat ==`
	len_lit_81 equ $ - lit_81
	rp_c_82 dq 3
	tl_84 db ``
	len_tl_84 equ $ - tl_84
	rp_c_85 dq 2
	lit_89 db `*`
	len_lit_89 equ $ - lit_89
	lit_90 db `\n`
	len_lit_90 equ $ - lit_90
	lit_91 db `end of stars`
	len_lit_91 equ $ - lit_91
	rp_c_92 dq 2
	lit_94 db `only the whole part counts`
	len_lit_94 equ $ - lit_94
	lit_95 db `== Iterate ==`
	len_lit_95 equ $ - lit_95
	lit_100 db `never printed`
	len_lit_100 equ $ - lit_100
	lit_105 db `== While ==`
	len_lit_105 equ $ - lit_105
	lit_114 db `Goodbye, `
	len_lit_114 equ $ - lit_114
	lit_116 db `!`
	len_lit_116 equ $ - lit_116
	lit_117 db `never reached`
	len_lit_117 equ $ - lit_117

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
    lea rsi, [rel lit_1]
	mov rdx, len_lit_1
	call PrintStr
	mov rsi, [rel v_language]
	mov rdx, [rel len_v_language]
	call PrintStr
	mov rdi, [rel v_year]
	call PrintInt
	movsd xmm0, [rel v_version]
	call PrintDec
	movzx rdi, byte [rel v_stable]
	call PrintBool
	call PrintPrefix
	lea rsi, [rel lit_2]
	mov rdx, len_lit_2
	call PrintStr
	lea rsi, [rel lit_3]
	mov rcx, len_lit_3
	mov rdi, [rel v_language]
	mov rdx, [rel len_v_language]
	call Concat
	mov [rel v_greeting], rax
	mov [rel len_v_greeting], rdx
	mov rsi, [rel v_greeting]
	mov rcx, [rel len_v_greeting]
	lea rdi, [rel lit_4]
	mov rdx, len_lit_4
	call Concat
	mov [rel v_greeting], rax
	mov [rel len_v_greeting], rdx
	mov rsi, [rel v_greeting]
	mov rdx, [rel len_v_greeting]
	call PrintStr
	lea rsi, [rel lit_5]
	mov rdx, len_lit_5
	call PrintStr
	lea rsi, [rel lit_6]
	mov rdx, len_lit_6
	call PrintStr
	mov rax, 1
	push rax
	mov rax, 2
	mov rcx, 3
	imul rax, rcx
	jo IntegerOverflow
	mov rcx, rax
	pop rax
	add rax, rcx
	jo IntegerOverflow
	mov rdi, rax
	call PrintInt
	mov rax, 1
	mov rcx, 2
	add rax, rcx
	jo IntegerOverflow
	mov rcx, 3
	imul rax, rcx
	jo IntegerOverflow
	mov rdi, rax
	call PrintInt
	mov rax, 2
	push rax
	mov rax, 3
	mov rcx, 2
	mov rdi, rax
	mov rsi, rcx
	call PowInt
	mov rcx, rax
	pop rax
	mov rdi, rax
	mov rsi, rcx
	call PowInt
	mov rdi, rax
	call PrintInt
	mov rax, 2
	mov rcx, 2
	mov rdi, rax
	mov rsi, rcx
	call PowInt
	neg rax
	jo IntegerOverflow
	mov rdi, rax
	call PrintInt
	mov rax, [rel v_year]
	mov rcx, 2000
	sub rax, rcx
	jo IntegerOverflow
	neg rax
	jo IntegerOverflow
	mov rdi, rax
	call PrintInt
	mov rax, 7
	mov rcx, 2
	call DivInt
	mov [rel v_whole], rax
	movsd xmm0, [rel num_7]
	movsd xmm1, [rel num_8]
	call DivDec
	movsd [rel v_exact], xmm0
	mov rdi, [rel v_whole]
	call PrintInt
	movsd xmm0, [rel v_exact]
	call PrintDec
	mov rax, [rel v_n]
	mov rcx, 5
	add rax, rcx
	jo IntegerOverflow
	mov [rel v_n], rax
	mov rax, [rel v_n]
	mov rcx, 3
	sub rax, rcx
	jo IntegerOverflow
	mov [rel v_n], rax
	mov rax, [rel v_n]
	mov rcx, 4
	imul rax, rcx
	jo IntegerOverflow
	mov [rel v_n], rax
	mov rax, [rel v_n]
	mov rcx, 6
	call DivInt
	mov [rel v_n], rax
	mov rax, [rel v_n]
	mov rcx, 2
	mov rdi, rax
	mov rsi, rcx
	call PowInt
	mov [rel v_n], rax
	mov rax, [rel v_n]
	mov rcx, 1
	add rax, rcx
	jo IntegerOverflow
	mov [rel v_n], rax
	mov rax, [rel v_n]
	mov rcx, 1
	sub rax, rcx
	jo IntegerOverflow
	mov [rel v_n], rax
	mov rdi, [rel v_n]
	call PrintInt
	cvtsi2sd xmm0, qword [rel v_whole]
	movsd [rel v_d], xmm0
	movsd xmm0, [rel v_d]
	movsd xmm1, [rel num_9]
	call DivDec
	movsd [rel v_d], xmm0
	movsd xmm0, [rel v_d]
	movsd xmm1, [rel num_10]
	addsd xmm0, xmm1
	call CheckDec
	movsd [rel v_d], xmm0
	movsd xmm0, [rel v_d]
	mov rdi, 2
	call PowDec
	movsd [rel v_d], xmm0
	movsd xmm0, [rel v_d]
	call PrintDec
	lea rsi, [rel lit_11]
	mov rdx, len_lit_11
	call PrintStr
	mov rax, [rel v_n]
	mov [rel v_scores + 16], rax
	movsd xmm0, [rel num_15]
	movsd xmm1, [rel num_16]
	call DivDec
	movsd [rel v_weights + 16], xmm0
	mov rcx, 0
	lea rbx, [rel v_scores]
	mov rax, [rbx + rcx*8]
	mov [rel tmp_18], rax
	mov rax, [rel tmp_18]
	mov rcx, 50
	cmp rax, rcx
	jge .true_17
	mov rax, 0
	jmp .end_17
	.true_17:
	mov rax, 1
	.end_17:
	mov [rel v_passed + 0], rax
	mov rcx, 1
	lea rbx, [rel v_scores]
	mov rax, [rbx + rcx*8]
	mov [rel tmp_20], rax
	mov rax, [rel tmp_20]
	mov rcx, 50
	cmp rax, rcx
	jge .true_19
	mov rax, 0
	jmp .end_19
	.true_19:
	mov rax, 1
	.end_19:
	mov [rel v_passed + 8], rax
	mov rcx, [rel v_last]
	cmp rcx, cnt_v_names
	jae IndexOutOfRange
	lea rbx, [rel v_names]
	mov rax, [rbx + rcx*8]
	mov [rel tmp_21], rax
	lea rbx, [rel len_v_names]
	mov rax, [rbx + rcx*8]
	mov [rel len_tmp_21], rax
	mov rsi, [rel tmp_21]
	mov rdx, [rel len_tmp_21]
	call PrintStr
	mov rax, [rel v_last]
	mov rcx, 1
	sub rax, rcx
	jo IntegerOverflow
	mov rcx, rax
	cmp rcx, cnt_v_names
	jae IndexOutOfRange
	lea rbx, [rel v_names]
	mov rax, [rbx + rcx*8]
	mov [rel tmp_22], rax
	lea rbx, [rel len_v_names]
	mov rax, [rbx + rcx*8]
	mov [rel len_tmp_22], rax
	mov rsi, [rel tmp_22]
	mov rcx, [rel len_tmp_22]
	lea rdi, [rel lit_23]
	mov rdx, len_lit_23
	call Concat
	mov rsi, rax
	mov rcx, rdx
	push rsi
	push rcx
	mov rcx, 0
	lea rbx, [rel v_names]
	mov rax, [rbx + rcx*8]
	mov [rel tmp_24], rax
	lea rbx, [rel len_v_names]
	mov rax, [rbx + rcx*8]
	mov [rel len_tmp_24], rax
	mov rdi, [rel tmp_24]
	mov rdx, [rel len_tmp_24]
	pop rcx
	pop rsi
	call Concat
	mov rsi, rax
	call PrintStr
	mov rcx, 0
	lea rbx, [rel v_scores]
	mov rax, [rbx + rcx*8]
	mov [rel tmp_25], rax
	cvtsi2sd xmm0, qword [rel tmp_25]
	sub rsp, 8
	movsd [rsp], xmm0
	mov rcx, 0
	lea rbx, [rel v_weights]
	mov rax, [rbx + rcx*8]
	mov [rel tmp_26], rax
	movsd xmm1, [rel tmp_26]
	movsd xmm0, [rsp]
	add rsp, 8
	mulsd xmm0, xmm1
	call CheckDec
	call PrintDec
	mov rcx, [rel v_last]
	cmp rcx, cnt_v_weights
	jae IndexOutOfRange
	lea rbx, [rel v_weights]
	mov rax, [rbx + rcx*8]
	mov [rel tmp_27], rax
	movsd xmm0, [rel tmp_27]
	call PrintDec
	mov rcx, 1
	lea rbx, [rel v_passed]
	mov rax, [rbx + rcx*8]
	mov [rel tmp_28], rax
	movzx rdi, byte [rel tmp_28]
	call PrintBool
	lea rsi, [rel lit_29]
	mov rdx, len_lit_29
	call PrintStr
	movzx rax, byte [rel v_stable]
	cmp rax, 0
	jne .true_30
	mov rax, [rel v_year]
	mov rcx, 2000
	cmp rax, rcx
	jg .true_30
	mov rdi, 0
	jmp .end_30
	.true_30:
	mov rdi, 1
	.end_30:
	call PrintBool
	movzx rax, byte [rel v_stable]
	push rax
	mov rcx, 0
	lea rbx, [rel v_passed]
	mov rax, [rbx + rcx*8]
	mov [rel tmp_31], rax
	movzx rcx, byte [rel tmp_31]
	pop rax
	xor rax, rcx
	mov rdi, rax
	call PrintBool
	mov rax, [rel v_whole]
	mov rcx, 3
	cmp rax, rcx
	jl .skip_33
	movsd xmm0, [rel v_exact]
	movsd xmm1, [rel num_34]
	ucomisd xmm0, xmm1
	jbe .true_32
	.skip_33:
	mov rdi, 0
	jmp .end_32
	.true_32:
	mov rdi, 1
	.end_32:
	call PrintBool
	mov rsi, [rel v_language]
	mov rcx, [rel len_v_language]
	lea rdi, [rel lit_37]
	mov rdx, len_lit_37
	call CompareStrings
	cmp rax, 1
	jne .skip_36
	mov rcx, 0
	lea rbx, [rel v_names]
	mov rax, [rbx + rcx*8]
	mov [rel tmp_38], rax
	lea rbx, [rel len_v_names]
	mov rax, [rbx + rcx*8]
	mov [rel len_tmp_38], rax
	mov rsi, [rel tmp_38]
	mov rcx, [rel len_tmp_38]
	push rsi
	push rcx
	mov rcx, 1
	lea rbx, [rel v_names]
	mov rax, [rbx + rcx*8]
	mov [rel tmp_39], rax
	lea rbx, [rel len_v_names]
	mov rax, [rbx + rcx*8]
	mov [rel len_tmp_39], rax
	mov rdi, [rel tmp_39]
	mov rdx, [rel len_tmp_39]
	pop rcx
	pop rsi
	call CompareStrings
	cmp rax, 1
	jne .true_35
	.skip_36:
	mov rdi, 0
	jmp .end_35
	.true_35:
	mov rdi, 1
	.end_35:
	call PrintBool
	mov rax, [rel v_last]
	mov rcx, 1
	add rax, rcx
	jo IntegerOverflow
	mov rcx, 3
	cmp rax, rcx
	jge .skip_41
	mov rax, [rel v_last]
	mov rcx, 1
	add rax, rcx
	jo IntegerOverflow
	mov rcx, rax
	cmp rcx, cnt_v_scores
	jae IndexOutOfRange
	lea rbx, [rel v_scores]
	mov rax, [rbx + rcx*8]
	mov [rel tmp_42], rax
	mov rax, [rel tmp_42]
	mov rcx, 0
	cmp rax, rcx
	je .true_40
	.skip_41:
	mov rdi, 0
	jmp .end_40
	.true_40:
	mov rdi, 1
	.end_40:
	call PrintBool
	mov rcx, 1
	lea rbx, [rel v_scores]
	mov rax, [rbx + rcx*8]
	mov [rel tmp_45], rax
	mov rax, [rel tmp_45]
	mov rcx, 90
	cmp rax, rcx
	jge .if_43_o
	mov rcx, 1
	lea rbx, [rel v_passed]
	mov rax, [rbx + rcx*8]
	mov [rel tmp_48], rax
	movzx rax, byte [rel tmp_48]
	cmp rax, 0
	jne .eif_47_o
	jmp .else_50_o

.if_43_o:
    lea rsi, [rel lit_46]
    mov rdx, len_lit_46
    call PrintStr
    jmp .cnt_44_o
.eif_47_o:
    lea rsi, [rel lit_49]
    mov rdx, len_lit_49
    call PrintStr
    jmp .cnt_44_o
.else_50_o:
    lea rsi, [rel lit_51]
    mov rdx, len_lit_51
    call PrintStr
    jmp .cnt_44_o
.cnt_44_o:
    lea rsi, [rel lit_52]
    mov rdx, len_lit_52
    call PrintStr
    mov rsi, [rel v_language]
    mov rcx, [rel len_v_language]
    lea rdi, [rel lit_55]
    mov rdx, len_lit_55
    call CompareStrings
    cmp rax, 1
    je .cs_54_o
    jmp .df_57_o
.cs_54_o:
    lea rsi, [rel lit_56]
    mov rdx, len_lit_56
    call PrintStr
    jmp .cnt_53_o
.df_57_o:
    lea rsi, [rel lit_58]
    mov rdx, len_lit_58
    call PrintStr
    jmp .cnt_53_o
.cnt_53_o:
    mov rax, [rel v_whole]
    mov rcx, -3
    cmp rax, rcx
    je .cs_60_o
    mov rax, [rel v_whole]
    mov rcx, 3
    cmp rax, rcx
    je .cs_62_o
    jmp .cnt_59_o
.cs_60_o:
    lea rsi, [rel lit_61]
    mov rdx, len_lit_61
    call PrintStr
    jmp .cnt_59_o
.cs_62_o:
    lea rsi, [rel lit_63]
    mov rdx, len_lit_63
    call PrintStr
    jmp .cnt_59_o
.cnt_59_o:
    movsd xmm0, [rel v_version]
    movsd xmm1, [rel num_66]
    ucomisd xmm0, xmm1
    je .cs_65_o
    movsd xmm0, [rel v_version]
    movsd xmm1, [rel num_69]
    ucomisd xmm0, xmm1
    je .cs_68_o
    jmp .cnt_64_o
.cs_65_o:
    lea rsi, [rel lit_67]
    mov rdx, len_lit_67
    call PrintStr
    jmp .cnt_64_o
.cs_68_o:
    lea rsi, [rel lit_70]
    mov rdx, len_lit_70
    call PrintStr
    jmp .cnt_64_o
.cnt_64_o:
    movzx rax, byte [rel v_stable]
    mov rcx, 1
    cmp rax, rcx
    je .cs_72_o
    movzx rax, byte [rel v_stable]
    mov rcx, 0
    cmp rax, rcx
    je .cs_74_o
    jmp .cnt_71_o
.cs_72_o:
    lea rsi, [rel lit_73]
    mov rdx, len_lit_73
    call PrintStr
    jmp .cnt_71_o
.cs_74_o:
    lea rsi, [rel lit_75]
    mov rdx, len_lit_75
    call PrintStr
    jmp .cnt_71_o
.cnt_71_o:
    mov rax, [rel v_year]
    mov rcx, 1999
    cmp rax, rcx
    je .cs_77_o
    jmp .df_79_o
.cs_77_o:
    lea rsi, [rel lit_78]
    mov rdx, len_lit_78
    call PrintStr
    jmp .cnt_76_o
.df_79_o:
    lea rsi, [rel lit_80]
    mov rdx, len_lit_80
    call PrintStr
    jmp .cnt_76_o
.cnt_76_o:
    lea rsi, [rel lit_81]
    mov rdx, len_lit_81
    call PrintStr
    mov qword [rel rp_i_82], 0
    mov qword [rel v_i], 0
    cmp qword [rel rp_c_82], 0
    jg .rp_82_o
    jmp .cnt_83_o
.rp_82_o:
    mov rdi, [rel v_i]
    call PrintInt
    inc qword [rel rp_i_82]
    mov rax, [rel rp_i_82]
    mov [rel v_i], rax
    mov rax, [rel rp_c_82]
    cmp rax, [rel rp_i_82]
    jg .rp_82_o
    jmp .cnt_83_o
.cnt_83_o:
    mov qword [rel rp_i_85], 0
    mov qword [rel v_row], 0
    cmp qword [rel rp_c_85], 0
    jg .rp_85_o
    jmp .cnt_86_o
.rp_85_o:
    mov rax, [rel v_row]
    mov rcx, 2
    add rax, rcx
    jo IntegerOverflow
    mov [rel rp_c_87], rax
    mov qword [rel rp_i_87], 0
    mov qword [rel v_column], 0
    cmp qword [rel rp_c_87], 0
    jg .rp_87_o
    jmp .cnt_88_o
.rp_87_o:
    mov rsi, [rel v_stars]
    mov rcx, [rel len_v_stars]
    lea rdi, [rel lit_89]
    mov rdx, len_lit_89
    call Concat
    mov [rel v_stars], rax
    mov [rel len_v_stars], rdx
    inc qword [rel rp_i_87]
    mov rax, [rel rp_i_87]
    mov [rel v_column], rax
    mov rax, [rel rp_c_87]
    cmp rax, [rel rp_i_87]
    jg .rp_87_o
    jmp .cnt_88_o
.cnt_88_o:
    mov rsi, [rel v_stars]
    mov rcx, [rel len_v_stars]
    lea rdi, [rel lit_90]
    mov rdx, len_lit_90
    call Concat
    mov [rel v_stars], rax
    mov [rel len_v_stars], rdx
    inc qword [rel rp_i_85]
    mov rax, [rel rp_i_85]
    mov [rel v_row], rax
    mov rax, [rel rp_c_85]
    cmp rax, [rel rp_i_85]
    jg .rp_85_o
    jmp .cnt_86_o
.cnt_86_o:
    mov rsi, [rel v_stars]
    mov rcx, [rel len_v_stars]
    lea rdi, [rel lit_91]
    mov rdx, len_lit_91
    call Concat
    mov rsi, rax
    call PrintStr
    mov qword [rel rp_i_92], 0
    mov qword [rel v_i@2], 0
    cmp qword [rel rp_c_92], 0
    jg .rp_92_o
    jmp .cnt_93_o
.rp_92_o:
    lea rsi, [rel lit_94]
    mov rdx, len_lit_94
    call PrintStr
    inc qword [rel rp_i_92]
    mov rax, [rel rp_i_92]
    mov [rel v_i@2], rax
    mov rax, [rel rp_c_92]
    cmp rax, [rel rp_i_92]
    jg .rp_92_o
    jmp .cnt_93_o
.cnt_93_o:
    lea rsi, [rel lit_95]
    mov rdx, len_lit_95
    call PrintStr
    mov qword [rel it_i_96], 0
    jmp .it_96_o
.it_96_o:
    mov rcx, [rel it_i_96]
    cmp rcx, cnt_v_names
    jge .cnt_97_o
    inc qword [rel it_i_96]
    lea rbx, [rel v_names]
    mov rax, [rbx + rcx*8]
    mov [rel v_e], rax
    lea rbx, [rel len_v_names]
    mov rax, [rbx + rcx*8]
    mov [rel len_v_e], rax
    mov rsi, [rel v_e]
    mov rdx, [rel len_v_e]
    call PrintStr
    jmp .it_96_o
.cnt_97_o:
    mov qword [rel it_i_98], 0
    jmp .it_98_o
.it_98_o:
    mov rcx, [rel it_i_98]
    cmp rcx, cnt_v_empty
    jge .cnt_99_o
    inc qword [rel it_i_98]
    lea rbx, [rel v_empty]
    mov rax, [rbx + rcx*8]
    mov [rel v_e@2], rax
    lea rsi, [rel lit_100]
    mov rdx, len_lit_100
    call PrintStr
    jmp .it_98_o
.cnt_99_o:
    mov qword [rel it_i_101], 0
    jmp .it_101_o
.it_101_o:
    mov rcx, [rel it_i_101]
    cmp rcx, cnt_v_scores
    jge .cnt_102_o
    inc qword [rel it_i_101]
    lea rbx, [rel v_scores]
    mov rax, [rbx + rcx*8]
    mov [rel v_score], rax
    mov rax, [rel v_score]
    mov rcx, 50
    cmp rax, rcx
    jl .if_103_o
    jmp .cnt_104_o
.if_103_o:
    jmp .it_101_o
    jmp .cnt_104_o
.cnt_104_o:
    mov rax, [rel v_sum]
    mov rcx, [rel v_score]
    add rax, rcx
    jo IntegerOverflow
    mov [rel v_sum], rax
    jmp .it_101_o
.cnt_102_o:
    mov rdi, [rel v_sum]
    call PrintInt
    lea rsi, [rel lit_105]
    mov rdx, len_lit_105
    call PrintStr
    jmp .wh_106_o
.wh_106_o:
    mov rax, 1
    cmp rax, 0
    je .cnt_107_o
    mov rax, [rel v_countdown]
    mov rcx, 1
    sub rax, rcx
    jo IntegerOverflow
    mov [rel v_countdown], rax
    mov rax, [rel v_countdown]
    mov rcx, 4
    cmp rax, rcx
    je .cs_109_o
    mov rax, [rel v_countdown]
    mov rcx, 1
    cmp rax, rcx
    je .cs_110_o
    jmp .cnt_108_o
.cs_109_o:
    jmp .wh_106_o
    jmp .cnt_108_o
.cs_110_o:
    jmp .cnt_107_o
    jmp .cnt_108_o
.cnt_108_o:
    mov rdi, [rel v_countdown]
    call PrintInt
    jmp .wh_106_o
.cnt_107_o:
    mov rax, [rel v_sum]
    mov rcx, 0
    cmp rax, rcx
    jg .if_111_o
    jmp .cnt_112_o
.if_111_o:
    lea rsi, [rel lit_114]
    mov rcx, len_lit_114
    push rsi
    push rcx
    mov rcx, 0
    lea rbx, [rel v_names]
    mov rax, [rbx + rcx*8]
    mov [rel tmp_115], rax
    lea rbx, [rel len_v_names]
    mov rax, [rbx + rcx*8]
    mov [rel len_tmp_115], rax
    mov rdi, [rel tmp_115]
    mov rdx, [rel len_tmp_115]
    pop rcx
    pop rsi
    call Concat
    mov rsi, rax
    mov rcx, rdx
    lea rdi, [rel lit_116]
    mov rdx, len_lit_116
    call Concat
    mov [rel tmp_113], rax
    mov [rel len_tmp_113], rdx
    call PrintPrefix
    mov rsi, [rel tmp_113]
    mov rdx, [rel len_tmp_113]
    call PrintStr
    mov eax, 60
    xor edi, edi
    syscall
    jmp .cnt_112_o
.cnt_112_o:
    lea rsi, [rel lit_117]
    mov rdx, len_lit_117
    call PrintStr
    mov eax, 60
    xor edi, edi
    syscall