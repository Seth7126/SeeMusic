using System;

namespace UnityEngine.VFX
{
	// Token: 0x02000076 RID: 118
	public enum VFXExpressionOperation
	{
		// Token: 0x040000F5 RID: 245
		None,
		// Token: 0x040000F6 RID: 246
		Value,
		// Token: 0x040000F7 RID: 247
		Combine2f,
		// Token: 0x040000F8 RID: 248
		Combine3f,
		// Token: 0x040000F9 RID: 249
		Combine4f,
		// Token: 0x040000FA RID: 250
		ExtractComponent,
		// Token: 0x040000FB RID: 251
		DeltaTime,
		// Token: 0x040000FC RID: 252
		TotalTime,
		// Token: 0x040000FD RID: 253
		SystemSeed,
		// Token: 0x040000FE RID: 254
		LocalToWorld,
		// Token: 0x040000FF RID: 255
		WorldToLocal,
		// Token: 0x04000100 RID: 256
		FrameIndex,
		// Token: 0x04000101 RID: 257
		PlayRate,
		// Token: 0x04000102 RID: 258
		UnscaledDeltaTime,
		// Token: 0x04000103 RID: 259
		ManagerMaxDeltaTime,
		// Token: 0x04000104 RID: 260
		ManagerFixedTimeStep,
		// Token: 0x04000105 RID: 261
		GameDeltaTime,
		// Token: 0x04000106 RID: 262
		GameUnscaledDeltaTime,
		// Token: 0x04000107 RID: 263
		GameSmoothDeltaTime,
		// Token: 0x04000108 RID: 264
		GameTotalTime,
		// Token: 0x04000109 RID: 265
		GameUnscaledTotalTime,
		// Token: 0x0400010A RID: 266
		GameTotalTimeSinceSceneLoad,
		// Token: 0x0400010B RID: 267
		GameTimeScale,
		// Token: 0x0400010C RID: 268
		Sin,
		// Token: 0x0400010D RID: 269
		Cos,
		// Token: 0x0400010E RID: 270
		Tan,
		// Token: 0x0400010F RID: 271
		ASin,
		// Token: 0x04000110 RID: 272
		ACos,
		// Token: 0x04000111 RID: 273
		ATan,
		// Token: 0x04000112 RID: 274
		Abs,
		// Token: 0x04000113 RID: 275
		Sign,
		// Token: 0x04000114 RID: 276
		Saturate,
		// Token: 0x04000115 RID: 277
		Ceil,
		// Token: 0x04000116 RID: 278
		Round,
		// Token: 0x04000117 RID: 279
		Frac,
		// Token: 0x04000118 RID: 280
		Floor,
		// Token: 0x04000119 RID: 281
		Log2,
		// Token: 0x0400011A RID: 282
		Mul,
		// Token: 0x0400011B RID: 283
		Divide,
		// Token: 0x0400011C RID: 284
		Add,
		// Token: 0x0400011D RID: 285
		Subtract,
		// Token: 0x0400011E RID: 286
		Min,
		// Token: 0x0400011F RID: 287
		Max,
		// Token: 0x04000120 RID: 288
		Pow,
		// Token: 0x04000121 RID: 289
		ATan2,
		// Token: 0x04000122 RID: 290
		TRSToMatrix,
		// Token: 0x04000123 RID: 291
		InverseMatrix,
		// Token: 0x04000124 RID: 292
		InverseTRSMatrix,
		// Token: 0x04000125 RID: 293
		TransposeMatrix,
		// Token: 0x04000126 RID: 294
		ExtractPositionFromMatrix,
		// Token: 0x04000127 RID: 295
		ExtractAnglesFromMatrix,
		// Token: 0x04000128 RID: 296
		ExtractScaleFromMatrix,
		// Token: 0x04000129 RID: 297
		TransformMatrix,
		// Token: 0x0400012A RID: 298
		TransformPos,
		// Token: 0x0400012B RID: 299
		TransformVec,
		// Token: 0x0400012C RID: 300
		TransformDir,
		// Token: 0x0400012D RID: 301
		TransformVector4,
		// Token: 0x0400012E RID: 302
		Vector3sToMatrix,
		// Token: 0x0400012F RID: 303
		Vector4sToMatrix,
		// Token: 0x04000130 RID: 304
		MatrixToVector3s,
		// Token: 0x04000131 RID: 305
		MatrixToVector4s,
		// Token: 0x04000132 RID: 306
		SampleCurve,
		// Token: 0x04000133 RID: 307
		SampleGradient,
		// Token: 0x04000134 RID: 308
		SampleMeshVertexFloat,
		// Token: 0x04000135 RID: 309
		SampleMeshVertexFloat2,
		// Token: 0x04000136 RID: 310
		SampleMeshVertexFloat3,
		// Token: 0x04000137 RID: 311
		SampleMeshVertexFloat4,
		// Token: 0x04000138 RID: 312
		SampleMeshVertexColor,
		// Token: 0x04000139 RID: 313
		SampleMeshIndex,
		// Token: 0x0400013A RID: 314
		VertexBufferFromMesh,
		// Token: 0x0400013B RID: 315
		VertexBufferFromSkinnedMeshRenderer,
		// Token: 0x0400013C RID: 316
		IndexBufferFromMesh,
		// Token: 0x0400013D RID: 317
		MeshFromSkinnedMeshRenderer,
		// Token: 0x0400013E RID: 318
		BakeCurve,
		// Token: 0x0400013F RID: 319
		BakeGradient,
		// Token: 0x04000140 RID: 320
		BitwiseLeftShift,
		// Token: 0x04000141 RID: 321
		BitwiseRightShift,
		// Token: 0x04000142 RID: 322
		BitwiseOr,
		// Token: 0x04000143 RID: 323
		BitwiseAnd,
		// Token: 0x04000144 RID: 324
		BitwiseXor,
		// Token: 0x04000145 RID: 325
		BitwiseComplement,
		// Token: 0x04000146 RID: 326
		CastUintToFloat,
		// Token: 0x04000147 RID: 327
		CastIntToFloat,
		// Token: 0x04000148 RID: 328
		CastFloatToUint,
		// Token: 0x04000149 RID: 329
		CastIntToUint,
		// Token: 0x0400014A RID: 330
		CastFloatToInt,
		// Token: 0x0400014B RID: 331
		CastUintToInt,
		// Token: 0x0400014C RID: 332
		RGBtoHSV,
		// Token: 0x0400014D RID: 333
		HSVtoRGB,
		// Token: 0x0400014E RID: 334
		Condition,
		// Token: 0x0400014F RID: 335
		Branch,
		// Token: 0x04000150 RID: 336
		GenerateRandom,
		// Token: 0x04000151 RID: 337
		GenerateFixedRandom,
		// Token: 0x04000152 RID: 338
		ExtractMatrixFromMainCamera,
		// Token: 0x04000153 RID: 339
		ExtractFOVFromMainCamera,
		// Token: 0x04000154 RID: 340
		ExtractNearPlaneFromMainCamera,
		// Token: 0x04000155 RID: 341
		ExtractFarPlaneFromMainCamera,
		// Token: 0x04000156 RID: 342
		ExtractAspectRatioFromMainCamera,
		// Token: 0x04000157 RID: 343
		ExtractPixelDimensionsFromMainCamera,
		// Token: 0x04000158 RID: 344
		ExtractLensShiftFromMainCamera,
		// Token: 0x04000159 RID: 345
		GetBufferFromMainCamera,
		// Token: 0x0400015A RID: 346
		IsMainCameraOrthographic,
		// Token: 0x0400015B RID: 347
		GetOrthographicSizeFromMainCamera,
		// Token: 0x0400015C RID: 348
		LogicalAnd,
		// Token: 0x0400015D RID: 349
		LogicalOr,
		// Token: 0x0400015E RID: 350
		LogicalNot,
		// Token: 0x0400015F RID: 351
		ValueNoise1D,
		// Token: 0x04000160 RID: 352
		ValueNoise2D,
		// Token: 0x04000161 RID: 353
		ValueNoise3D,
		// Token: 0x04000162 RID: 354
		ValueCurlNoise2D,
		// Token: 0x04000163 RID: 355
		ValueCurlNoise3D,
		// Token: 0x04000164 RID: 356
		PerlinNoise1D,
		// Token: 0x04000165 RID: 357
		PerlinNoise2D,
		// Token: 0x04000166 RID: 358
		PerlinNoise3D,
		// Token: 0x04000167 RID: 359
		PerlinCurlNoise2D,
		// Token: 0x04000168 RID: 360
		PerlinCurlNoise3D,
		// Token: 0x04000169 RID: 361
		CellularNoise1D,
		// Token: 0x0400016A RID: 362
		CellularNoise2D,
		// Token: 0x0400016B RID: 363
		CellularNoise3D,
		// Token: 0x0400016C RID: 364
		CellularCurlNoise2D,
		// Token: 0x0400016D RID: 365
		CellularCurlNoise3D,
		// Token: 0x0400016E RID: 366
		VoroNoise2D,
		// Token: 0x0400016F RID: 367
		MeshVertexCount,
		// Token: 0x04000170 RID: 368
		MeshChannelOffset,
		// Token: 0x04000171 RID: 369
		MeshChannelInfos,
		// Token: 0x04000172 RID: 370
		MeshVertexStride,
		// Token: 0x04000173 RID: 371
		MeshIndexCount,
		// Token: 0x04000174 RID: 372
		MeshIndexFormat,
		// Token: 0x04000175 RID: 373
		BufferStride,
		// Token: 0x04000176 RID: 374
		BufferCount,
		// Token: 0x04000177 RID: 375
		TextureWidth,
		// Token: 0x04000178 RID: 376
		TextureHeight,
		// Token: 0x04000179 RID: 377
		TextureDepth,
		// Token: 0x0400017A RID: 378
		ReadEventAttribute,
		// Token: 0x0400017B RID: 379
		SpawnerStateNewLoop,
		// Token: 0x0400017C RID: 380
		SpawnerStateLoopState,
		// Token: 0x0400017D RID: 381
		SpawnerStateSpawnCount,
		// Token: 0x0400017E RID: 382
		SpawnerStateDeltaTime,
		// Token: 0x0400017F RID: 383
		SpawnerStateTotalTime,
		// Token: 0x04000180 RID: 384
		SpawnerStateDelayBeforeLoop,
		// Token: 0x04000181 RID: 385
		SpawnerStateLoopDuration,
		// Token: 0x04000182 RID: 386
		SpawnerStateDelayAfterLoop,
		// Token: 0x04000183 RID: 387
		SpawnerStateLoopIndex,
		// Token: 0x04000184 RID: 388
		SpawnerStateLoopCount
	}
}
