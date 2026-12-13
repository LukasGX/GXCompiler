section .data
    s1 db "Hello", 10
	len_s1 equ $ - s1
	s2 db "Hello", 10
	len_s2 equ $ - s2
	s3 db "World", 10
	len_s3 equ $ - s3
	a dq 5
	b dq 10
	d1 dq 1.5
	d2 dq 10.5

section .rodata
    bool_0 db 0
	lit_2 db "FAIL: bool if", 10
	len_lit_2 equ $ - lit_2
	bool_4 db 1
	lit_6 db "PASS: bool true via else if", 10
	len_lit_6 equ $ - lit_6
	lit_8 db "FAIL: bool else", 10
	len_lit_8 equ $ - lit_8
	bool_9 db 0
	lit_11 db "FAIL: str", 10
	len_lit_11 equ $ - lit_11
	lit_13 db "Hello", 10
	len_lit_13 equ $ - lit_13
	lit_14 db "Hello", 10
	len_lit_14 equ $ - lit_14
	lit_16 db "PASS: str lit == lit", 10
	len_lit_16 equ $ - lit_16
	lit_18 db "FAIL: str lit == lit", 10
	len_lit_18 equ $ - lit_18
	bool_19 db 0
	lit_21 db "FAIL: str", 10
	len_lit_21 equ $ - lit_21
	lit_24 db "PASS: str id == id", 10
	len_lit_24 equ $ - lit_24
	lit_26 db "FAIL: str id == id", 10
	len_lit_26 equ $ - lit_26
	bool_27 db 0
	lit_29 db "FAIL: str", 10
	len_lit_29 equ $ - lit_29
	lit_31 db "Hello", 10
	len_lit_31 equ $ - lit_31
	lit_33 db "PASS: str id == lit", 10
	len_lit_33 equ $ - lit_33
	lit_35 db "FAIL: str id == lit", 10
	len_lit_35 equ $ - lit_35
	bool_36 db 0
	lit_38 db "FAIL: str", 10
	len_lit_38 equ $ - lit_38
	lit_40 db "Hello", 10
	len_lit_40 equ $ - lit_40
	lit_42 db "PASS: str lit == id", 10
	len_lit_42 equ $ - lit_42
	lit_44 db "FAIL: str lit == id", 10
	len_lit_44 equ $ - lit_44
	bool_45 db 0
	lit_47 db "FAIL: str", 10
	len_lit_47 equ $ - lit_47
	lit_49 db "Hello", 10
	len_lit_49 equ $ - lit_49
	lit_50 db "World", 10
	len_lit_50 equ $ - lit_50
	lit_52 db "PASS: str lit != lit", 10
	len_lit_52 equ $ - lit_52
	lit_54 db "FAIL: str lit != lit", 10
	len_lit_54 equ $ - lit_54
	bool_55 db 0
	lit_57 db "FAIL: str", 10
	len_lit_57 equ $ - lit_57
	lit_60 db "PASS: str id != id", 10
	len_lit_60 equ $ - lit_60
	lit_62 db "FAIL: str id != id", 10
	len_lit_62 equ $ - lit_62
	bool_63 db 0
	lit_65 db "FAIL: str", 10
	len_lit_65 equ $ - lit_65
	lit_67 db "World", 10
	len_lit_67 equ $ - lit_67
	lit_69 db "PASS: str id != lit", 10
	len_lit_69 equ $ - lit_69
	lit_71 db "FAIL: str id != lit", 10
	len_lit_71 equ $ - lit_71
	bool_72 db 0
	lit_74 db "FAIL: str", 10
	len_lit_74 equ $ - lit_74
	lit_76 db "World", 10
	len_lit_76 equ $ - lit_76
	lit_78 db "PASS: str lit != id", 10
	len_lit_78 equ $ - lit_78
	lit_80 db "FAIL: str lit != id", 10
	len_lit_80 equ $ - lit_80
	bool_81 db 0
	lit_83 db "FAIL: int", 10
	len_lit_83 equ $ - lit_83
	num_85 dq 5
	num_86 dq 5
	lit_88 db "PASS: int num == num", 10
	len_lit_88 equ $ - lit_88
	lit_90 db "FAIL: int num == num", 10
	len_lit_90 equ $ - lit_90
	bool_91 db 0
	lit_93 db "FAIL: int", 10
	len_lit_93 equ $ - lit_93
	lit_96 db "PASS: int id == id", 10
	len_lit_96 equ $ - lit_96
	lit_98 db "FAIL: int id == id", 10
	len_lit_98 equ $ - lit_98
	bool_99 db 0
	lit_101 db "FAIL: int", 10
	len_lit_101 equ $ - lit_101
	num_103 dq 5
	lit_105 db "PASS: int id == num", 10
	len_lit_105 equ $ - lit_105
	lit_107 db "FAIL: int id == num", 10
	len_lit_107 equ $ - lit_107
	bool_108 db 0
	lit_110 db "FAIL: int", 10
	len_lit_110 equ $ - lit_110
	num_112 dq 5
	lit_114 db "PASS: int num == id", 10
	len_lit_114 equ $ - lit_114
	lit_116 db "FAIL: int num == id", 10
	len_lit_116 equ $ - lit_116
	bool_117 db 0
	lit_119 db "FAIL: int", 10
	len_lit_119 equ $ - lit_119
	num_121 dq 5
	num_122 dq 5
	lit_124 db "PASS: int ==", 10
	len_lit_124 equ $ - lit_124
	lit_126 db "FAIL: int ==", 10
	len_lit_126 equ $ - lit_126
	bool_127 db 0
	lit_129 db "FAIL: int", 10
	len_lit_129 equ $ - lit_129
	num_131 dq 5
	num_132 dq 10
	lit_134 db "PASS: int !=", 10
	len_lit_134 equ $ - lit_134
	lit_136 db "FAIL: int !=", 10
	len_lit_136 equ $ - lit_136
	bool_137 db 0
	lit_139 db "FAIL: int", 10
	len_lit_139 equ $ - lit_139
	num_141 dq 5
	num_142 dq 10
	lit_144 db "PASS: int <", 10
	len_lit_144 equ $ - lit_144
	lit_146 db "FAIL: int <", 10
	len_lit_146 equ $ - lit_146
	bool_147 db 0
	lit_149 db "FAIL: int", 10
	len_lit_149 equ $ - lit_149
	num_151 dq 5
	num_152 dq 5
	lit_154 db "PASS: int <=", 10
	len_lit_154 equ $ - lit_154
	lit_156 db "FAIL: int <=", 10
	len_lit_156 equ $ - lit_156
	bool_157 db 0
	lit_159 db "FAIL: int", 10
	len_lit_159 equ $ - lit_159
	num_161 dq 10
	num_162 dq 5
	lit_164 db "PASS: int >", 10
	len_lit_164 equ $ - lit_164
	lit_166 db "FAIL: int >", 10
	len_lit_166 equ $ - lit_166
	bool_167 db 0
	lit_169 db "FAIL: int", 10
	len_lit_169 equ $ - lit_169
	num_171 dq 5
	num_172 dq 5
	lit_174 db "PASS: int >=", 10
	len_lit_174 equ $ - lit_174
	lit_176 db "FAIL: int >=", 10
	len_lit_176 equ $ - lit_176
	bool_177 db 0
	lit_179 db "FAIL: int", 10
	len_lit_179 equ $ - lit_179
	lit_182 db "PASS: int id ==", 10
	len_lit_182 equ $ - lit_182
	lit_184 db "FAIL: int id ==", 10
	len_lit_184 equ $ - lit_184
	bool_185 db 0
	lit_187 db "FAIL: int", 10
	len_lit_187 equ $ - lit_187
	lit_190 db "PASS: int id !=", 10
	len_lit_190 equ $ - lit_190
	lit_192 db "FAIL: int id !=", 10
	len_lit_192 equ $ - lit_192
	bool_193 db 0
	lit_195 db "FAIL: int", 10
	len_lit_195 equ $ - lit_195
	lit_198 db "PASS: int id <", 10
	len_lit_198 equ $ - lit_198
	lit_200 db "FAIL: int id <", 10
	len_lit_200 equ $ - lit_200
	bool_201 db 0
	lit_203 db "FAIL: int", 10
	len_lit_203 equ $ - lit_203
	lit_206 db "PASS: int id <=", 10
	len_lit_206 equ $ - lit_206
	lit_208 db "FAIL: int id <=", 10
	len_lit_208 equ $ - lit_208
	bool_209 db 0
	lit_211 db "FAIL: int", 10
	len_lit_211 equ $ - lit_211
	lit_214 db "PASS: int id >", 10
	len_lit_214 equ $ - lit_214
	lit_216 db "FAIL: int id >", 10
	len_lit_216 equ $ - lit_216
	bool_217 db 0
	lit_219 db "FAIL: int", 10
	len_lit_219 equ $ - lit_219
	lit_222 db "PASS: int id >=", 10
	len_lit_222 equ $ - lit_222
	lit_224 db "FAIL: int id >=", 10
	len_lit_224 equ $ - lit_224
	bool_225 db 0
	lit_227 db "FAIL: dec", 10
	len_lit_227 equ $ - lit_227
	num_229 dq 1.5
	num_230 dq 1.5
	lit_232 db "PASS: dec num == num", 10
	len_lit_232 equ $ - lit_232
	lit_234 db "FAIL: dec num == num", 10
	len_lit_234 equ $ - lit_234
	bool_235 db 0
	lit_237 db "FAIL: dec", 10
	len_lit_237 equ $ - lit_237
	lit_240 db "PASS: dec id == id", 10
	len_lit_240 equ $ - lit_240
	lit_242 db "FAIL: dec id == id", 10
	len_lit_242 equ $ - lit_242
	bool_243 db 0
	lit_245 db "FAIL: dec", 10
	len_lit_245 equ $ - lit_245
	num_247 dq 1.5
	lit_249 db "PASS: dec id == num", 10
	len_lit_249 equ $ - lit_249
	lit_251 db "FAIL: dec id == num", 10
	len_lit_251 equ $ - lit_251
	bool_252 db 0
	lit_254 db "FAIL: dec", 10
	len_lit_254 equ $ - lit_254
	num_256 dq 1.5
	lit_258 db "PASS: dec num == id", 10
	len_lit_258 equ $ - lit_258
	lit_260 db "FAIL: dec num == id", 10
	len_lit_260 equ $ - lit_260
	bool_261 db 0
	lit_263 db "FAIL: dec", 10
	len_lit_263 equ $ - lit_263
	num_265 dq 1.5
	num_266 dq 1.5
	lit_268 db "PASS: dec ==", 10
	len_lit_268 equ $ - lit_268
	lit_270 db "FAIL: dec ==", 10
	len_lit_270 equ $ - lit_270
	bool_271 db 0
	lit_273 db "FAIL: dec", 10
	len_lit_273 equ $ - lit_273
	num_275 dq 1.5
	num_276 dq 10.5
	lit_278 db "PASS: dec !=", 10
	len_lit_278 equ $ - lit_278
	lit_280 db "FAIL: dec !=", 10
	len_lit_280 equ $ - lit_280
	bool_281 db 0
	lit_283 db "FAIL: dec", 10
	len_lit_283 equ $ - lit_283
	num_285 dq 1.5
	num_286 dq 10.5
	lit_288 db "PASS: dec <", 10
	len_lit_288 equ $ - lit_288
	lit_290 db "FAIL: dec <", 10
	len_lit_290 equ $ - lit_290
	bool_291 db 0
	lit_293 db "FAIL: dec", 10
	len_lit_293 equ $ - lit_293
	num_295 dq 1.5
	num_296 dq 1.5
	lit_298 db "PASS: dec <=", 10
	len_lit_298 equ $ - lit_298
	lit_300 db "FAIL: dec <=", 10
	len_lit_300 equ $ - lit_300
	bool_301 db 0
	lit_303 db "FAIL: dec", 10
	len_lit_303 equ $ - lit_303
	num_305 dq 10.5
	num_306 dq 1.5
	lit_308 db "PASS: dec >", 10
	len_lit_308 equ $ - lit_308
	lit_310 db "FAIL: dec >", 10
	len_lit_310 equ $ - lit_310
	bool_311 db 0
	lit_313 db "FAIL: dec", 10
	len_lit_313 equ $ - lit_313
	num_315 dq 1.5
	num_316 dq 1.5
	lit_318 db "PASS: dec >=", 10
	len_lit_318 equ $ - lit_318
	lit_320 db "FAIL: dec >=", 10
	len_lit_320 equ $ - lit_320
	bool_321 db 0
	lit_323 db "FAIL: dec", 10
	len_lit_323 equ $ - lit_323
	lit_326 db "PASS: dec id ==", 10
	len_lit_326 equ $ - lit_326
	lit_328 db "FAIL: dec id ==", 10
	len_lit_328 equ $ - lit_328
	bool_329 db 0
	lit_331 db "FAIL: dec", 10
	len_lit_331 equ $ - lit_331
	lit_334 db "PASS: dec id !=", 10
	len_lit_334 equ $ - lit_334
	lit_336 db "FAIL: dec id !=", 10
	len_lit_336 equ $ - lit_336
	bool_337 db 0
	lit_339 db "FAIL: dec", 10
	len_lit_339 equ $ - lit_339
	lit_342 db "PASS: dec id <", 10
	len_lit_342 equ $ - lit_342
	lit_344 db "FAIL: dec id <", 10
	len_lit_344 equ $ - lit_344
	bool_345 db 0
	lit_347 db "FAIL: dec", 10
	len_lit_347 equ $ - lit_347
	lit_350 db "PASS: dec id <=", 10
	len_lit_350 equ $ - lit_350
	lit_352 db "FAIL: dec id <=", 10
	len_lit_352 equ $ - lit_352
	bool_353 db 0
	lit_355 db "FAIL: dec", 10
	len_lit_355 equ $ - lit_355
	lit_358 db "PASS: dec id >", 10
	len_lit_358 equ $ - lit_358
	lit_360 db "FAIL: dec id >", 10
	len_lit_360 equ $ - lit_360
	bool_361 db 0
	lit_363 db "FAIL: dec", 10
	len_lit_363 equ $ - lit_363
	lit_366 db "PASS: dec id >=", 10
	len_lit_366 equ $ - lit_366
	lit_368 db "FAIL: dec id >=", 10
	len_lit_368 equ $ - lit_368
	bool_369 db 0
	lit_371 db "FAIL: mixed", 10
	len_lit_371 equ $ - lit_371
	num_373 dq 5
	num_374 dq 5.0
	lit_376 db "PASS: int == dec", 10
	len_lit_376 equ $ - lit_376
	lit_378 db "FAIL: int == dec", 10
	len_lit_378 equ $ - lit_378
	bool_379 db 0
	lit_381 db "FAIL: mixed", 10
	len_lit_381 equ $ - lit_381
	num_383 dq 5
	num_384 dq 5.5
	lit_386 db "PASS: int != dec", 10
	len_lit_386 equ $ - lit_386
	lit_388 db "FAIL: int != dec", 10
	len_lit_388 equ $ - lit_388
	bool_389 db 0
	lit_391 db "FAIL: mixed", 10
	len_lit_391 equ $ - lit_391
	num_393 dq 5
	num_394 dq 5.5
	lit_396 db "PASS: int < dec", 10
	len_lit_396 equ $ - lit_396
	lit_398 db "FAIL: int < dec", 10
	len_lit_398 equ $ - lit_398
	bool_399 db 0
	lit_401 db "FAIL: mixed", 10
	len_lit_401 equ $ - lit_401
	num_403 dq 5.5
	num_404 dq 5
	lit_406 db "PASS: dec > int", 10
	len_lit_406 equ $ - lit_406
	lit_408 db "FAIL: dec > int", 10
	len_lit_408 equ $ - lit_408
	bool_409 db 0
	lit_411 db "FAIL: mixed", 10
	len_lit_411 equ $ - lit_411
	num_413 dq 5.0
	lit_415 db "PASS: int id == dec num", 10
	len_lit_415 equ $ - lit_415
	lit_417 db "FAIL: int id == dec num", 10
	len_lit_417 equ $ - lit_417
	bool_418 db 0
	lit_420 db "FAIL: mixed", 10
	len_lit_420 equ $ - lit_420
	num_422 dq 5.0
	lit_424 db "PASS: dec num == int id", 10
	len_lit_424 equ $ - lit_424
	lit_426 db "FAIL: dec num == int id", 10
	len_lit_426 equ $ - lit_426
	bool_427 db 0
	lit_429 db "FAIL: mixed", 10
	len_lit_429 equ $ - lit_429
	lit_432 db "PASS: int id < dec id", 10
	len_lit_432 equ $ - lit_432
	lit_434 db "FAIL: int id < dec id", 10
	len_lit_434 equ $ - lit_434
	bool_435 db 0
	lit_437 db "FAIL: mixed", 10
	len_lit_437 equ $ - lit_437
	lit_440 db "PASS: dec id > int id", 10
	len_lit_440 equ $ - lit_440
	lit_442 db "FAIL: dec id > int id", 10
	len_lit_442 equ $ - lit_442
	bool_443 db 0
	lit_445 db "FAIL: first branch", 10
	len_lit_445 equ $ - lit_445
	bool_447 db 0
	lit_449 db "FAIL: second branch", 10
	len_lit_449 equ $ - lit_449
	bool_450 db 0
	lit_452 db "FAIL: third branch", 10
	len_lit_452 equ $ - lit_452
	bool_453 db 1
	lit_455 db "PASS: fourth branch", 10
	len_lit_455 equ $ - lit_455
	lit_457 db "FAIL: final else", 10
	len_lit_457 equ $ - lit_457
	bool_458 db 0
	lit_460 db "FAIL: else test if", 10
	len_lit_460 equ $ - lit_460
	bool_462 db 0
	lit_464 db "FAIL: else test else-if", 10
	len_lit_464 equ $ - lit_464
	lit_466 db "PASS: final else", 10
	len_lit_466 equ $ - lit_466
	bool_467 db 1
	lit_469 db "PASS: first matching branch", 10
	len_lit_469 equ $ - lit_469
	bool_471 db 1
	lit_473 db "FAIL: second branch also executed", 10
	len_lit_473 equ $ - lit_473
	lit_475 db "FAIL: else also executed", 10
	len_lit_475 equ $ - lit_475

section .text
global _start
extern PrintInt
extern PrintDec
extern PrintBool
extern PrintPrefix
extern CompareStrings

_start:
    movzx eax, byte [rel bool_0]
	cmp eax, 0
	jg .if_1_o
	movzx eax, byte [rel bool_4]
	cmp eax, 0
	jg .eif_5_o
	jmp .else_7_o
	jmp .cnt_3_o

.if_1_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_2
    mov rdx, len_lit_2
    syscall
    jmp .cnt_3_o
.eif_5_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_6
    mov rdx, len_lit_6
    syscall
    jmp .cnt_3_o
.else_7_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_8
    mov rdx, len_lit_8
    syscall
    jmp .cnt_3_o
.cnt_3_o:
    movzx eax, byte [rel bool_9]
    cmp eax, 0
    jg .if_10_o
    lea rsi, [rel lit_13]
    lea rdi, [rel lit_14]
    mov rcx, len_lit_13
    mov rdx, len_lit_14
    call CompareStrings
    cmp rax, 1
    je .eif_15_o
    jmp .else_17_o
    jmp .cnt_12_o
.if_10_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_11
    mov rdx, len_lit_11
    syscall
    jmp .cnt_12_o
.eif_15_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_16
    mov rdx, len_lit_16
    syscall
    jmp .cnt_12_o
.else_17_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_18
    mov rdx, len_lit_18
    syscall
    jmp .cnt_12_o
.cnt_12_o:
    movzx eax, byte [rel bool_19]
    cmp eax, 0
    jg .if_20_o
    lea rsi, [rel s1]
    lea rdi, [rel s2]
    mov rcx, len_s1
    mov rdx, len_s2
    call CompareStrings
    cmp rax, 1
    je .eif_23_o
    jmp .else_25_o
    jmp .cnt_22_o
.if_20_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_21
    mov rdx, len_lit_21
    syscall
    jmp .cnt_22_o
.eif_23_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_24
    mov rdx, len_lit_24
    syscall
    jmp .cnt_22_o
.else_25_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_26
    mov rdx, len_lit_26
    syscall
    jmp .cnt_22_o
.cnt_22_o:
    movzx eax, byte [rel bool_27]
    cmp eax, 0
    jg .if_28_o
    lea rsi, [rel s1]
    lea rdi, [rel lit_31]
    mov rcx, len_s1
    mov rdx, len_lit_31
    call CompareStrings
    cmp rax, 1
    je .eif_32_o
    jmp .else_34_o
    jmp .cnt_30_o
.if_28_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_29
    mov rdx, len_lit_29
    syscall
    jmp .cnt_30_o
.eif_32_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_33
    mov rdx, len_lit_33
    syscall
    jmp .cnt_30_o
.else_34_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_35
    mov rdx, len_lit_35
    syscall
    jmp .cnt_30_o
.cnt_30_o:
    movzx eax, byte [rel bool_36]
    cmp eax, 0
    jg .if_37_o
    lea rsi, [rel lit_40]
    lea rdi, [rel s2]
    mov rcx, len_lit_40
    mov rdx, len_s2
    call CompareStrings
    cmp rax, 1
    je .eif_41_o
    jmp .else_43_o
    jmp .cnt_39_o
.if_37_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_38
    mov rdx, len_lit_38
    syscall
    jmp .cnt_39_o
.eif_41_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_42
    mov rdx, len_lit_42
    syscall
    jmp .cnt_39_o
.else_43_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_44
    mov rdx, len_lit_44
    syscall
    jmp .cnt_39_o
.cnt_39_o:
    movzx eax, byte [rel bool_45]
    cmp eax, 0
    jg .if_46_o
    lea rsi, [rel lit_49]
    lea rdi, [rel lit_50]
    mov rcx, len_lit_49
    mov rdx, len_lit_50
    call CompareStrings
    cmp rax, 0
    je .eif_51_o
    jmp .else_53_o
    jmp .cnt_48_o
.if_46_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_47
    mov rdx, len_lit_47
    syscall
    jmp .cnt_48_o
.eif_51_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_52
    mov rdx, len_lit_52
    syscall
    jmp .cnt_48_o
.else_53_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_54
    mov rdx, len_lit_54
    syscall
    jmp .cnt_48_o
.cnt_48_o:
    movzx eax, byte [rel bool_55]
    cmp eax, 0
    jg .if_56_o
    lea rsi, [rel s1]
    lea rdi, [rel s3]
    mov rcx, len_s1
    mov rdx, len_s3
    call CompareStrings
    cmp rax, 0
    je .eif_59_o
    jmp .else_61_o
    jmp .cnt_58_o
.if_56_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_57
    mov rdx, len_lit_57
    syscall
    jmp .cnt_58_o
.eif_59_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_60
    mov rdx, len_lit_60
    syscall
    jmp .cnt_58_o
.else_61_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_62
    mov rdx, len_lit_62
    syscall
    jmp .cnt_58_o
.cnt_58_o:
    movzx eax, byte [rel bool_63]
    cmp eax, 0
    jg .if_64_o
    lea rsi, [rel s1]
    lea rdi, [rel lit_67]
    mov rcx, len_s1
    mov rdx, len_lit_67
    call CompareStrings
    cmp rax, 0
    je .eif_68_o
    jmp .else_70_o
    jmp .cnt_66_o
.if_64_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_65
    mov rdx, len_lit_65
    syscall
    jmp .cnt_66_o
.eif_68_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_69
    mov rdx, len_lit_69
    syscall
    jmp .cnt_66_o
.else_70_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_71
    mov rdx, len_lit_71
    syscall
    jmp .cnt_66_o
.cnt_66_o:
    movzx eax, byte [rel bool_72]
    cmp eax, 0
    jg .if_73_o
    lea rsi, [rel lit_76]
    lea rdi, [rel s2]
    mov rcx, len_lit_76
    mov rdx, len_s2
    call CompareStrings
    cmp rax, 0
    je .eif_77_o
    jmp .else_79_o
    jmp .cnt_75_o
.if_73_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_74
    mov rdx, len_lit_74
    syscall
    jmp .cnt_75_o
.eif_77_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_78
    mov rdx, len_lit_78
    syscall
    jmp .cnt_75_o
.else_79_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_80
    mov rdx, len_lit_80
    syscall
    jmp .cnt_75_o
.cnt_75_o:
    movzx eax, byte [rel bool_81]
    cmp eax, 0
    jg .if_82_o
    mov rax, [rel num_85]
    mov rbx, [rel num_86]
    cmp rax, rbx
    je .eif_87_o
    jmp .else_89_o
    jmp .cnt_84_o
.if_82_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_83
    mov rdx, len_lit_83
    syscall
    jmp .cnt_84_o
.eif_87_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_88
    mov rdx, len_lit_88
    syscall
    jmp .cnt_84_o
.else_89_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_90
    mov rdx, len_lit_90
    syscall
    jmp .cnt_84_o
.cnt_84_o:
    movzx eax, byte [rel bool_91]
    cmp eax, 0
    jg .if_92_o
    mov rax, [rel a]
    mov rbx, [rel a]
    cmp rax, rbx
    je .eif_95_o
    jmp .else_97_o
    jmp .cnt_94_o
.if_92_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_93
    mov rdx, len_lit_93
    syscall
    jmp .cnt_94_o
.eif_95_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_96
    mov rdx, len_lit_96
    syscall
    jmp .cnt_94_o
.else_97_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_98
    mov rdx, len_lit_98
    syscall
    jmp .cnt_94_o
.cnt_94_o:
    movzx eax, byte [rel bool_99]
    cmp eax, 0
    jg .if_100_o
    mov rax, [rel a]
    mov rbx, [rel num_103]
    cmp rax, rbx
    je .eif_104_o
    jmp .else_106_o
    jmp .cnt_102_o
.if_100_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_101
    mov rdx, len_lit_101
    syscall
    jmp .cnt_102_o
.eif_104_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_105
    mov rdx, len_lit_105
    syscall
    jmp .cnt_102_o
.else_106_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_107
    mov rdx, len_lit_107
    syscall
    jmp .cnt_102_o
.cnt_102_o:
    movzx eax, byte [rel bool_108]
    cmp eax, 0
    jg .if_109_o
    mov rax, [rel num_112]
    mov rbx, [rel a]
    cmp rax, rbx
    je .eif_113_o
    jmp .else_115_o
    jmp .cnt_111_o
.if_109_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_110
    mov rdx, len_lit_110
    syscall
    jmp .cnt_111_o
.eif_113_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_114
    mov rdx, len_lit_114
    syscall
    jmp .cnt_111_o
.else_115_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_116
    mov rdx, len_lit_116
    syscall
    jmp .cnt_111_o
.cnt_111_o:
    movzx eax, byte [rel bool_117]
    cmp eax, 0
    jg .if_118_o
    mov rax, [rel num_121]
    mov rbx, [rel num_122]
    cmp rax, rbx
    je .eif_123_o
    jmp .else_125_o
    jmp .cnt_120_o
.if_118_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_119
    mov rdx, len_lit_119
    syscall
    jmp .cnt_120_o
.eif_123_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_124
    mov rdx, len_lit_124
    syscall
    jmp .cnt_120_o
.else_125_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_126
    mov rdx, len_lit_126
    syscall
    jmp .cnt_120_o
.cnt_120_o:
    movzx eax, byte [rel bool_127]
    cmp eax, 0
    jg .if_128_o
    mov rax, [rel num_131]
    mov rbx, [rel num_132]
    cmp rax, rbx
    jne .eif_133_o
    jmp .else_135_o
    jmp .cnt_130_o
.if_128_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_129
    mov rdx, len_lit_129
    syscall
    jmp .cnt_130_o
.eif_133_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_134
    mov rdx, len_lit_134
    syscall
    jmp .cnt_130_o
.else_135_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_136
    mov rdx, len_lit_136
    syscall
    jmp .cnt_130_o
.cnt_130_o:
    movzx eax, byte [rel bool_137]
    cmp eax, 0
    jg .if_138_o
    mov rax, [rel num_141]
    mov rbx, [rel num_142]
    cmp rax, rbx
    jl .eif_143_o
    jmp .else_145_o
    jmp .cnt_140_o
.if_138_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_139
    mov rdx, len_lit_139
    syscall
    jmp .cnt_140_o
.eif_143_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_144
    mov rdx, len_lit_144
    syscall
    jmp .cnt_140_o
.else_145_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_146
    mov rdx, len_lit_146
    syscall
    jmp .cnt_140_o
.cnt_140_o:
    movzx eax, byte [rel bool_147]
    cmp eax, 0
    jg .if_148_o
    mov rax, [rel num_151]
    mov rbx, [rel num_152]
    cmp rax, rbx
    jle .eif_153_o
    jmp .else_155_o
    jmp .cnt_150_o
.if_148_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_149
    mov rdx, len_lit_149
    syscall
    jmp .cnt_150_o
.eif_153_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_154
    mov rdx, len_lit_154
    syscall
    jmp .cnt_150_o
.else_155_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_156
    mov rdx, len_lit_156
    syscall
    jmp .cnt_150_o
.cnt_150_o:
    movzx eax, byte [rel bool_157]
    cmp eax, 0
    jg .if_158_o
    mov rax, [rel num_161]
    mov rbx, [rel num_162]
    cmp rax, rbx
    jg .eif_163_o
    jmp .else_165_o
    jmp .cnt_160_o
.if_158_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_159
    mov rdx, len_lit_159
    syscall
    jmp .cnt_160_o
.eif_163_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_164
    mov rdx, len_lit_164
    syscall
    jmp .cnt_160_o
.else_165_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_166
    mov rdx, len_lit_166
    syscall
    jmp .cnt_160_o
.cnt_160_o:
    movzx eax, byte [rel bool_167]
    cmp eax, 0
    jg .if_168_o
    mov rax, [rel num_171]
    mov rbx, [rel num_172]
    cmp rax, rbx
    jge .eif_173_o
    jmp .else_175_o
    jmp .cnt_170_o
.if_168_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_169
    mov rdx, len_lit_169
    syscall
    jmp .cnt_170_o
.eif_173_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_174
    mov rdx, len_lit_174
    syscall
    jmp .cnt_170_o
.else_175_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_176
    mov rdx, len_lit_176
    syscall
    jmp .cnt_170_o
.cnt_170_o:
    movzx eax, byte [rel bool_177]
    cmp eax, 0
    jg .if_178_o
    mov rax, [rel a]
    mov rbx, [rel a]
    cmp rax, rbx
    je .eif_181_o
    jmp .else_183_o
    jmp .cnt_180_o
.if_178_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_179
    mov rdx, len_lit_179
    syscall
    jmp .cnt_180_o
.eif_181_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_182
    mov rdx, len_lit_182
    syscall
    jmp .cnt_180_o
.else_183_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_184
    mov rdx, len_lit_184
    syscall
    jmp .cnt_180_o
.cnt_180_o:
    movzx eax, byte [rel bool_185]
    cmp eax, 0
    jg .if_186_o
    mov rax, [rel a]
    mov rbx, [rel b]
    cmp rax, rbx
    jne .eif_189_o
    jmp .else_191_o
    jmp .cnt_188_o
.if_186_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_187
    mov rdx, len_lit_187
    syscall
    jmp .cnt_188_o
.eif_189_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_190
    mov rdx, len_lit_190
    syscall
    jmp .cnt_188_o
.else_191_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_192
    mov rdx, len_lit_192
    syscall
    jmp .cnt_188_o
.cnt_188_o:
    movzx eax, byte [rel bool_193]
    cmp eax, 0
    jg .if_194_o
    mov rax, [rel a]
    mov rbx, [rel b]
    cmp rax, rbx
    jl .eif_197_o
    jmp .else_199_o
    jmp .cnt_196_o
.if_194_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_195
    mov rdx, len_lit_195
    syscall
    jmp .cnt_196_o
.eif_197_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_198
    mov rdx, len_lit_198
    syscall
    jmp .cnt_196_o
.else_199_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_200
    mov rdx, len_lit_200
    syscall
    jmp .cnt_196_o
.cnt_196_o:
    movzx eax, byte [rel bool_201]
    cmp eax, 0
    jg .if_202_o
    mov rax, [rel a]
    mov rbx, [rel a]
    cmp rax, rbx
    jle .eif_205_o
    jmp .else_207_o
    jmp .cnt_204_o
.if_202_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_203
    mov rdx, len_lit_203
    syscall
    jmp .cnt_204_o
.eif_205_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_206
    mov rdx, len_lit_206
    syscall
    jmp .cnt_204_o
.else_207_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_208
    mov rdx, len_lit_208
    syscall
    jmp .cnt_204_o
.cnt_204_o:
    movzx eax, byte [rel bool_209]
    cmp eax, 0
    jg .if_210_o
    mov rax, [rel b]
    mov rbx, [rel a]
    cmp rax, rbx
    jg .eif_213_o
    jmp .else_215_o
    jmp .cnt_212_o
.if_210_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_211
    mov rdx, len_lit_211
    syscall
    jmp .cnt_212_o
.eif_213_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_214
    mov rdx, len_lit_214
    syscall
    jmp .cnt_212_o
.else_215_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_216
    mov rdx, len_lit_216
    syscall
    jmp .cnt_212_o
.cnt_212_o:
    movzx eax, byte [rel bool_217]
    cmp eax, 0
    jg .if_218_o
    mov rax, [rel a]
    mov rbx, [rel a]
    cmp rax, rbx
    jge .eif_221_o
    jmp .else_223_o
    jmp .cnt_220_o
.if_218_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_219
    mov rdx, len_lit_219
    syscall
    jmp .cnt_220_o
.eif_221_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_222
    mov rdx, len_lit_222
    syscall
    jmp .cnt_220_o
.else_223_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_224
    mov rdx, len_lit_224
    syscall
    jmp .cnt_220_o
.cnt_220_o:
    movzx eax, byte [rel bool_225]
    cmp eax, 0
    jg .if_226_o
    movsd xmm0, [rel num_229]
    movsd xmm1, [rel num_230]
    ucomisd xmm0, xmm1
    je .eif_231_o
    jmp .else_233_o
    jmp .cnt_228_o
.if_226_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_227
    mov rdx, len_lit_227
    syscall
    jmp .cnt_228_o
.eif_231_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_232
    mov rdx, len_lit_232
    syscall
    jmp .cnt_228_o
.else_233_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_234
    mov rdx, len_lit_234
    syscall
    jmp .cnt_228_o
.cnt_228_o:
    movzx eax, byte [rel bool_235]
    cmp eax, 0
    jg .if_236_o
    movsd xmm0, [rel d1]
    movsd xmm1, [rel d1]
    ucomisd xmm0, xmm1
    je .eif_239_o
    jmp .else_241_o
    jmp .cnt_238_o
.if_236_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_237
    mov rdx, len_lit_237
    syscall
    jmp .cnt_238_o
.eif_239_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_240
    mov rdx, len_lit_240
    syscall
    jmp .cnt_238_o
.else_241_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_242
    mov rdx, len_lit_242
    syscall
    jmp .cnt_238_o
.cnt_238_o:
    movzx eax, byte [rel bool_243]
    cmp eax, 0
    jg .if_244_o
    movsd xmm0, [rel d1]
    movsd xmm1, [rel num_247]
    ucomisd xmm0, xmm1
    je .eif_248_o
    jmp .else_250_o
    jmp .cnt_246_o
.if_244_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_245
    mov rdx, len_lit_245
    syscall
    jmp .cnt_246_o
.eif_248_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_249
    mov rdx, len_lit_249
    syscall
    jmp .cnt_246_o
.else_250_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_251
    mov rdx, len_lit_251
    syscall
    jmp .cnt_246_o
.cnt_246_o:
    movzx eax, byte [rel bool_252]
    cmp eax, 0
    jg .if_253_o
    movsd xmm0, [rel num_256]
    movsd xmm1, [rel d1]
    ucomisd xmm0, xmm1
    je .eif_257_o
    jmp .else_259_o
    jmp .cnt_255_o
.if_253_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_254
    mov rdx, len_lit_254
    syscall
    jmp .cnt_255_o
.eif_257_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_258
    mov rdx, len_lit_258
    syscall
    jmp .cnt_255_o
.else_259_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_260
    mov rdx, len_lit_260
    syscall
    jmp .cnt_255_o
.cnt_255_o:
    movzx eax, byte [rel bool_261]
    cmp eax, 0
    jg .if_262_o
    movsd xmm0, [rel num_265]
    movsd xmm1, [rel num_266]
    ucomisd xmm0, xmm1
    je .eif_267_o
    jmp .else_269_o
    jmp .cnt_264_o
.if_262_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_263
    mov rdx, len_lit_263
    syscall
    jmp .cnt_264_o
.eif_267_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_268
    mov rdx, len_lit_268
    syscall
    jmp .cnt_264_o
.else_269_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_270
    mov rdx, len_lit_270
    syscall
    jmp .cnt_264_o
.cnt_264_o:
    movzx eax, byte [rel bool_271]
    cmp eax, 0
    jg .if_272_o
    movsd xmm0, [rel num_275]
    movsd xmm1, [rel num_276]
    ucomisd xmm0, xmm1
    jne .eif_277_o
    jmp .else_279_o
    jmp .cnt_274_o
.if_272_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_273
    mov rdx, len_lit_273
    syscall
    jmp .cnt_274_o
.eif_277_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_278
    mov rdx, len_lit_278
    syscall
    jmp .cnt_274_o
.else_279_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_280
    mov rdx, len_lit_280
    syscall
    jmp .cnt_274_o
.cnt_274_o:
    movzx eax, byte [rel bool_281]
    cmp eax, 0
    jg .if_282_o
    movsd xmm0, [rel num_285]
    movsd xmm1, [rel num_286]
    ucomisd xmm0, xmm1
    jb .eif_287_o
    jmp .else_289_o
    jmp .cnt_284_o
.if_282_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_283
    mov rdx, len_lit_283
    syscall
    jmp .cnt_284_o
.eif_287_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_288
    mov rdx, len_lit_288
    syscall
    jmp .cnt_284_o
.else_289_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_290
    mov rdx, len_lit_290
    syscall
    jmp .cnt_284_o
.cnt_284_o:
    movzx eax, byte [rel bool_291]
    cmp eax, 0
    jg .if_292_o
    movsd xmm0, [rel num_295]
    movsd xmm1, [rel num_296]
    ucomisd xmm0, xmm1
    jbe .eif_297_o
    jmp .else_299_o
    jmp .cnt_294_o
.if_292_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_293
    mov rdx, len_lit_293
    syscall
    jmp .cnt_294_o
.eif_297_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_298
    mov rdx, len_lit_298
    syscall
    jmp .cnt_294_o
.else_299_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_300
    mov rdx, len_lit_300
    syscall
    jmp .cnt_294_o
.cnt_294_o:
    movzx eax, byte [rel bool_301]
    cmp eax, 0
    jg .if_302_o
    movsd xmm0, [rel num_305]
    movsd xmm1, [rel num_306]
    ucomisd xmm0, xmm1
    ja .eif_307_o
    jmp .else_309_o
    jmp .cnt_304_o
.if_302_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_303
    mov rdx, len_lit_303
    syscall
    jmp .cnt_304_o
.eif_307_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_308
    mov rdx, len_lit_308
    syscall
    jmp .cnt_304_o
.else_309_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_310
    mov rdx, len_lit_310
    syscall
    jmp .cnt_304_o
.cnt_304_o:
    movzx eax, byte [rel bool_311]
    cmp eax, 0
    jg .if_312_o
    movsd xmm0, [rel num_315]
    movsd xmm1, [rel num_316]
    ucomisd xmm0, xmm1
    jae .eif_317_o
    jmp .else_319_o
    jmp .cnt_314_o
.if_312_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_313
    mov rdx, len_lit_313
    syscall
    jmp .cnt_314_o
.eif_317_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_318
    mov rdx, len_lit_318
    syscall
    jmp .cnt_314_o
.else_319_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_320
    mov rdx, len_lit_320
    syscall
    jmp .cnt_314_o
.cnt_314_o:
    movzx eax, byte [rel bool_321]
    cmp eax, 0
    jg .if_322_o
    movsd xmm0, [rel d1]
    movsd xmm1, [rel d1]
    ucomisd xmm0, xmm1
    je .eif_325_o
    jmp .else_327_o
    jmp .cnt_324_o
.if_322_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_323
    mov rdx, len_lit_323
    syscall
    jmp .cnt_324_o
.eif_325_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_326
    mov rdx, len_lit_326
    syscall
    jmp .cnt_324_o
.else_327_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_328
    mov rdx, len_lit_328
    syscall
    jmp .cnt_324_o
.cnt_324_o:
    movzx eax, byte [rel bool_329]
    cmp eax, 0
    jg .if_330_o
    movsd xmm0, [rel d1]
    movsd xmm1, [rel d2]
    ucomisd xmm0, xmm1
    jne .eif_333_o
    jmp .else_335_o
    jmp .cnt_332_o
.if_330_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_331
    mov rdx, len_lit_331
    syscall
    jmp .cnt_332_o
.eif_333_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_334
    mov rdx, len_lit_334
    syscall
    jmp .cnt_332_o
.else_335_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_336
    mov rdx, len_lit_336
    syscall
    jmp .cnt_332_o
.cnt_332_o:
    movzx eax, byte [rel bool_337]
    cmp eax, 0
    jg .if_338_o
    movsd xmm0, [rel d1]
    movsd xmm1, [rel d2]
    ucomisd xmm0, xmm1
    jb .eif_341_o
    jmp .else_343_o
    jmp .cnt_340_o
.if_338_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_339
    mov rdx, len_lit_339
    syscall
    jmp .cnt_340_o
.eif_341_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_342
    mov rdx, len_lit_342
    syscall
    jmp .cnt_340_o
.else_343_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_344
    mov rdx, len_lit_344
    syscall
    jmp .cnt_340_o
.cnt_340_o:
    movzx eax, byte [rel bool_345]
    cmp eax, 0
    jg .if_346_o
    movsd xmm0, [rel d1]
    movsd xmm1, [rel d1]
    ucomisd xmm0, xmm1
    jbe .eif_349_o
    jmp .else_351_o
    jmp .cnt_348_o
.if_346_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_347
    mov rdx, len_lit_347
    syscall
    jmp .cnt_348_o
.eif_349_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_350
    mov rdx, len_lit_350
    syscall
    jmp .cnt_348_o
.else_351_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_352
    mov rdx, len_lit_352
    syscall
    jmp .cnt_348_o
.cnt_348_o:
    movzx eax, byte [rel bool_353]
    cmp eax, 0
    jg .if_354_o
    movsd xmm0, [rel d2]
    movsd xmm1, [rel d1]
    ucomisd xmm0, xmm1
    ja .eif_357_o
    jmp .else_359_o
    jmp .cnt_356_o
.if_354_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_355
    mov rdx, len_lit_355
    syscall
    jmp .cnt_356_o
.eif_357_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_358
    mov rdx, len_lit_358
    syscall
    jmp .cnt_356_o
.else_359_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_360
    mov rdx, len_lit_360
    syscall
    jmp .cnt_356_o
.cnt_356_o:
    movzx eax, byte [rel bool_361]
    cmp eax, 0
    jg .if_362_o
    movsd xmm0, [rel d1]
    movsd xmm1, [rel d1]
    ucomisd xmm0, xmm1
    jae .eif_365_o
    jmp .else_367_o
    jmp .cnt_364_o
.if_362_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_363
    mov rdx, len_lit_363
    syscall
    jmp .cnt_364_o
.eif_365_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_366
    mov rdx, len_lit_366
    syscall
    jmp .cnt_364_o
.else_367_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_368
    mov rdx, len_lit_368
    syscall
    jmp .cnt_364_o
.cnt_364_o:
    movzx eax, byte [rel bool_369]
    cmp eax, 0
    jg .if_370_o
    mov rax, [rel num_373]
    cvtsi2sd xmm0, rax
    movsd xmm1, [rel num_374]
    ucomisd xmm0, xmm1
    je .eif_375_o
    jmp .else_377_o
    jmp .cnt_372_o
.if_370_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_371
    mov rdx, len_lit_371
    syscall
    jmp .cnt_372_o
.eif_375_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_376
    mov rdx, len_lit_376
    syscall
    jmp .cnt_372_o
.else_377_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_378
    mov rdx, len_lit_378
    syscall
    jmp .cnt_372_o
.cnt_372_o:
    movzx eax, byte [rel bool_379]
    cmp eax, 0
    jg .if_380_o
    mov rax, [rel num_383]
    cvtsi2sd xmm0, rax
    movsd xmm1, [rel num_384]
    ucomisd xmm0, xmm1
    jne .eif_385_o
    jmp .else_387_o
    jmp .cnt_382_o
.if_380_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_381
    mov rdx, len_lit_381
    syscall
    jmp .cnt_382_o
.eif_385_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_386
    mov rdx, len_lit_386
    syscall
    jmp .cnt_382_o
.else_387_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_388
    mov rdx, len_lit_388
    syscall
    jmp .cnt_382_o
.cnt_382_o:
    movzx eax, byte [rel bool_389]
    cmp eax, 0
    jg .if_390_o
    mov rax, [rel num_393]
    cvtsi2sd xmm0, rax
    movsd xmm1, [rel num_394]
    ucomisd xmm0, xmm1
    jb .eif_395_o
    jmp .else_397_o
    jmp .cnt_392_o
.if_390_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_391
    mov rdx, len_lit_391
    syscall
    jmp .cnt_392_o
.eif_395_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_396
    mov rdx, len_lit_396
    syscall
    jmp .cnt_392_o
.else_397_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_398
    mov rdx, len_lit_398
    syscall
    jmp .cnt_392_o
.cnt_392_o:
    movzx eax, byte [rel bool_399]
    cmp eax, 0
    jg .if_400_o
    movsd xmm0, [rel num_403]
    mov rax, [rel num_404]
    cvtsi2sd xmm1, rax
    ucomisd xmm0, xmm1
    ja .eif_405_o
    jmp .else_407_o
    jmp .cnt_402_o
.if_400_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_401
    mov rdx, len_lit_401
    syscall
    jmp .cnt_402_o
.eif_405_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_406
    mov rdx, len_lit_406
    syscall
    jmp .cnt_402_o
.else_407_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_408
    mov rdx, len_lit_408
    syscall
    jmp .cnt_402_o
.cnt_402_o:
    movzx eax, byte [rel bool_409]
    cmp eax, 0
    jg .if_410_o
    mov rax, [rel a]
    cvtsi2sd xmm0, rax
    movsd xmm1, [rel num_413]
    ucomisd xmm0, xmm1
    je .eif_414_o
    jmp .else_416_o
    jmp .cnt_412_o
.if_410_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_411
    mov rdx, len_lit_411
    syscall
    jmp .cnt_412_o
.eif_414_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_415
    mov rdx, len_lit_415
    syscall
    jmp .cnt_412_o
.else_416_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_417
    mov rdx, len_lit_417
    syscall
    jmp .cnt_412_o
.cnt_412_o:
    movzx eax, byte [rel bool_418]
    cmp eax, 0
    jg .if_419_o
    movsd xmm0, [rel num_422]
    mov rax, [rel a]
    cvtsi2sd xmm1, rax
    ucomisd xmm0, xmm1
    je .eif_423_o
    jmp .else_425_o
    jmp .cnt_421_o
.if_419_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_420
    mov rdx, len_lit_420
    syscall
    jmp .cnt_421_o
.eif_423_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_424
    mov rdx, len_lit_424
    syscall
    jmp .cnt_421_o
.else_425_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_426
    mov rdx, len_lit_426
    syscall
    jmp .cnt_421_o
.cnt_421_o:
    movzx eax, byte [rel bool_427]
    cmp eax, 0
    jg .if_428_o
    mov rax, [rel a]
    cvtsi2sd xmm0, rax
    movsd xmm1, [rel d2]
    ucomisd xmm0, xmm1
    jb .eif_431_o
    jmp .else_433_o
    jmp .cnt_430_o
.if_428_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_429
    mov rdx, len_lit_429
    syscall
    jmp .cnt_430_o
.eif_431_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_432
    mov rdx, len_lit_432
    syscall
    jmp .cnt_430_o
.else_433_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_434
    mov rdx, len_lit_434
    syscall
    jmp .cnt_430_o
.cnt_430_o:
    movzx eax, byte [rel bool_435]
    cmp eax, 0
    jg .if_436_o
    movsd xmm0, [rel d2]
    mov rax, [rel a]
    cvtsi2sd xmm1, rax
    ucomisd xmm0, xmm1
    ja .eif_439_o
    jmp .else_441_o
    jmp .cnt_438_o
.if_436_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_437
    mov rdx, len_lit_437
    syscall
    jmp .cnt_438_o
.eif_439_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_440
    mov rdx, len_lit_440
    syscall
    jmp .cnt_438_o
.else_441_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_442
    mov rdx, len_lit_442
    syscall
    jmp .cnt_438_o
.cnt_438_o:
    movzx eax, byte [rel bool_443]
    cmp eax, 0
    jg .if_444_o
    movzx eax, byte [rel bool_447]
    cmp eax, 0
    jg .eif_448_o
    movzx eax, byte [rel bool_450]
    cmp eax, 0
    jg .eif_451_o
    movzx eax, byte [rel bool_453]
    cmp eax, 0
    jg .eif_454_o
    jmp .else_456_o
    jmp .cnt_446_o
.if_444_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_445
    mov rdx, len_lit_445
    syscall
    jmp .cnt_446_o
.eif_448_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_449
    mov rdx, len_lit_449
    syscall
    jmp .cnt_446_o
.eif_451_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_452
    mov rdx, len_lit_452
    syscall
    jmp .cnt_446_o
.eif_454_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_455
    mov rdx, len_lit_455
    syscall
    jmp .cnt_446_o
.else_456_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_457
    mov rdx, len_lit_457
    syscall
    jmp .cnt_446_o
.cnt_446_o:
    movzx eax, byte [rel bool_458]
    cmp eax, 0
    jg .if_459_o
    movzx eax, byte [rel bool_462]
    cmp eax, 0
    jg .eif_463_o
    jmp .else_465_o
    jmp .cnt_461_o
.if_459_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_460
    mov rdx, len_lit_460
    syscall
    jmp .cnt_461_o
.eif_463_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_464
    mov rdx, len_lit_464
    syscall
    jmp .cnt_461_o
.else_465_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_466
    mov rdx, len_lit_466
    syscall
    jmp .cnt_461_o
.cnt_461_o:
    movzx eax, byte [rel bool_467]
    cmp eax, 0
    jg .if_468_o
    movzx eax, byte [rel bool_471]
    cmp eax, 0
    jg .eif_472_o
    jmp .else_474_o
    jmp .cnt_470_o
.if_468_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_469
    mov rdx, len_lit_469
    syscall
    jmp .cnt_470_o
.eif_472_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_473
    mov rdx, len_lit_473
    syscall
    jmp .cnt_470_o
.else_474_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_475
    mov rdx, len_lit_475
    syscall
    jmp .cnt_470_o
.cnt_470_o:
    mov eax, 60
    xor edi, edi
    syscall