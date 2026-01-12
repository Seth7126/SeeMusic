using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000114 RID: 276
	public static class Hammersley : Object
	{
		// Token: 0x06000D15 RID: 3349 RVA: 0x0003DE48 File Offset: 0x0003C048
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932193, XrefRangeEnd = 932235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Initialize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hammersley.NativeMethodInfoPtr_Initialize_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x0003DE7C File Offset: 0x0003C07C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932235, XrefRangeEnd = 932257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BindConstants(CommandBuffer cmd, ComputeShader cs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Hammersley.NativeMethodInfoPtr_BindConstants_Public_Static_Void_CommandBuffer_ComputeShader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x0003DEE0 File Offset: 0x0003C0E0
		// Note: this type is marked as 'beforefieldinit'.
		static Hammersley()
		{
			Il2CppClassPointerStore<Hammersley>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "Hammersley");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Hammersley>.NativeClassPtr);
			Hammersley.NativeFieldInfoPtr_k_Hammersley2dSeq16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hammersley>.NativeClassPtr, "k_Hammersley2dSeq16");
			Hammersley.NativeFieldInfoPtr_k_Hammersley2dSeq32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hammersley>.NativeClassPtr, "k_Hammersley2dSeq32");
			Hammersley.NativeFieldInfoPtr_k_Hammersley2dSeq64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hammersley>.NativeClassPtr, "k_Hammersley2dSeq64");
			Hammersley.NativeFieldInfoPtr_k_Hammersley2dSeq256 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hammersley>.NativeClassPtr, "k_Hammersley2dSeq256");
			Hammersley.NativeFieldInfoPtr_s_hammersley2DSeq16Id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hammersley>.NativeClassPtr, "s_hammersley2DSeq16Id");
			Hammersley.NativeFieldInfoPtr_s_hammersley2DSeq32Id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hammersley>.NativeClassPtr, "s_hammersley2DSeq32Id");
			Hammersley.NativeFieldInfoPtr_s_hammersley2DSeq64Id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hammersley>.NativeClassPtr, "s_hammersley2DSeq64Id");
			Hammersley.NativeFieldInfoPtr_s_hammersley2DSeq256Id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hammersley>.NativeClassPtr, "s_hammersley2DSeq256Id");
			Hammersley.NativeMethodInfoPtr_Initialize_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hammersley>.NativeClassPtr, 100664602);
			Hammersley.NativeMethodInfoPtr_BindConstants_Public_Static_Void_CommandBuffer_ComputeShader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Hammersley>.NativeClassPtr, 100664603);
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public Hammersley(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000D19 RID: 3353 RVA: 0x0003DFD8 File Offset: 0x0003C1D8
		// (set) Token: 0x06000D1A RID: 3354 RVA: 0x0003E003 File Offset: 0x0003C203
		public unsafe static Il2CppStructArray<float> k_Hammersley2dSeq16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Hammersley.NativeFieldInfoPtr_k_Hammersley2dSeq16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Hammersley.NativeFieldInfoPtr_k_Hammersley2dSeq16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000D1B RID: 3355 RVA: 0x0003E018 File Offset: 0x0003C218
		// (set) Token: 0x06000D1C RID: 3356 RVA: 0x0003E043 File Offset: 0x0003C243
		public unsafe static Il2CppStructArray<float> k_Hammersley2dSeq32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Hammersley.NativeFieldInfoPtr_k_Hammersley2dSeq32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Hammersley.NativeFieldInfoPtr_k_Hammersley2dSeq32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000D1D RID: 3357 RVA: 0x0003E058 File Offset: 0x0003C258
		// (set) Token: 0x06000D1E RID: 3358 RVA: 0x0003E083 File Offset: 0x0003C283
		public unsafe static Il2CppStructArray<float> k_Hammersley2dSeq64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Hammersley.NativeFieldInfoPtr_k_Hammersley2dSeq64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Hammersley.NativeFieldInfoPtr_k_Hammersley2dSeq64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000D1F RID: 3359 RVA: 0x0003E098 File Offset: 0x0003C298
		// (set) Token: 0x06000D20 RID: 3360 RVA: 0x0003E0C3 File Offset: 0x0003C2C3
		public unsafe static Il2CppStructArray<float> k_Hammersley2dSeq256
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Hammersley.NativeFieldInfoPtr_k_Hammersley2dSeq256, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Hammersley.NativeFieldInfoPtr_k_Hammersley2dSeq256, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000D21 RID: 3361 RVA: 0x0003E0D8 File Offset: 0x0003C2D8
		// (set) Token: 0x06000D22 RID: 3362 RVA: 0x0003E0F6 File Offset: 0x0003C2F6
		public unsafe static int s_hammersley2DSeq16Id
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Hammersley.NativeFieldInfoPtr_s_hammersley2DSeq16Id, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Hammersley.NativeFieldInfoPtr_s_hammersley2DSeq16Id, (void*)(&value));
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000D23 RID: 3363 RVA: 0x0003E108 File Offset: 0x0003C308
		// (set) Token: 0x06000D24 RID: 3364 RVA: 0x0003E126 File Offset: 0x0003C326
		public unsafe static int s_hammersley2DSeq32Id
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Hammersley.NativeFieldInfoPtr_s_hammersley2DSeq32Id, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Hammersley.NativeFieldInfoPtr_s_hammersley2DSeq32Id, (void*)(&value));
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000D25 RID: 3365 RVA: 0x0003E138 File Offset: 0x0003C338
		// (set) Token: 0x06000D26 RID: 3366 RVA: 0x0003E156 File Offset: 0x0003C356
		public unsafe static int s_hammersley2DSeq64Id
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Hammersley.NativeFieldInfoPtr_s_hammersley2DSeq64Id, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Hammersley.NativeFieldInfoPtr_s_hammersley2DSeq64Id, (void*)(&value));
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000D27 RID: 3367 RVA: 0x0003E168 File Offset: 0x0003C368
		// (set) Token: 0x06000D28 RID: 3368 RVA: 0x0003E186 File Offset: 0x0003C386
		public unsafe static int s_hammersley2DSeq256Id
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Hammersley.NativeFieldInfoPtr_s_hammersley2DSeq256Id, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Hammersley.NativeFieldInfoPtr_s_hammersley2DSeq256Id, (void*)(&value));
			}
		}

		// Token: 0x04000976 RID: 2422
		private static readonly IntPtr NativeFieldInfoPtr_k_Hammersley2dSeq16;

		// Token: 0x04000977 RID: 2423
		private static readonly IntPtr NativeFieldInfoPtr_k_Hammersley2dSeq32;

		// Token: 0x04000978 RID: 2424
		private static readonly IntPtr NativeFieldInfoPtr_k_Hammersley2dSeq64;

		// Token: 0x04000979 RID: 2425
		private static readonly IntPtr NativeFieldInfoPtr_k_Hammersley2dSeq256;

		// Token: 0x0400097A RID: 2426
		private static readonly IntPtr NativeFieldInfoPtr_s_hammersley2DSeq16Id;

		// Token: 0x0400097B RID: 2427
		private static readonly IntPtr NativeFieldInfoPtr_s_hammersley2DSeq32Id;

		// Token: 0x0400097C RID: 2428
		private static readonly IntPtr NativeFieldInfoPtr_s_hammersley2DSeq64Id;

		// Token: 0x0400097D RID: 2429
		private static readonly IntPtr NativeFieldInfoPtr_s_hammersley2DSeq256Id;

		// Token: 0x0400097E RID: 2430
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Static_Void_0;

		// Token: 0x0400097F RID: 2431
		private static readonly IntPtr NativeMethodInfoPtr_BindConstants_Public_Static_Void_CommandBuffer_ComputeShader_0;

		// Token: 0x02000115 RID: 277
		[StructLayout(2)]
		public struct Hammersley2dSeq16
		{
			// Token: 0x06000D29 RID: 3369 RVA: 0x0003E196 File Offset: 0x0003C396
			// Note: this type is marked as 'beforefieldinit'.
			static Hammersley2dSeq16()
			{
				Il2CppClassPointerStore<Hammersley.Hammersley2dSeq16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Hammersley>.NativeClassPtr, "Hammersley2dSeq16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq16>.NativeClassPtr);
				Hammersley.Hammersley2dSeq16.NativeFieldInfoPtr_hammersley2dSeq16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq16>.NativeClassPtr, "hammersley2dSeq16");
			}

			// Token: 0x06000D2A RID: 3370 RVA: 0x0003E1CA File Offset: 0x0003C3CA
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq16>.NativeClassPtr, ref this));
			}

			// Token: 0x04000980 RID: 2432
			private static readonly IntPtr NativeFieldInfoPtr_hammersley2dSeq16;

			// Token: 0x04000981 RID: 2433
			[FieldOffset(0)]
			public Hammersley.Hammersley2dSeq16._hammersley2dSeq16_e__FixedBuffer hammersley2dSeq16;

			// Token: 0x02000116 RID: 278
			[ObfuscatedName("UnityEngine.Rendering.Hammersley/Hammersley2dSeq16/<hammersley2dSeq16>e__FixedBuffer")]
			[StructLayout(2)]
			public struct _hammersley2dSeq16_e__FixedBuffer
			{
				// Token: 0x06000D2B RID: 3371 RVA: 0x0003E1DC File Offset: 0x0003C3DC
				// Note: this type is marked as 'beforefieldinit'.
				static _hammersley2dSeq16_e__FixedBuffer()
				{
					Il2CppClassPointerStore<Hammersley.Hammersley2dSeq16._hammersley2dSeq16_e__FixedBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq16>.NativeClassPtr, "<hammersley2dSeq16>e__FixedBuffer");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq16._hammersley2dSeq16_e__FixedBuffer>.NativeClassPtr);
					Hammersley.Hammersley2dSeq16._hammersley2dSeq16_e__FixedBuffer.NativeFieldInfoPtr_FixedElementField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq16._hammersley2dSeq16_e__FixedBuffer>.NativeClassPtr, "FixedElementField");
				}

				// Token: 0x06000D2C RID: 3372 RVA: 0x0003E210 File Offset: 0x0003C410
				public Object BoxIl2CppObject()
				{
					return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq16._hammersley2dSeq16_e__FixedBuffer>.NativeClassPtr, ref this));
				}

				// Token: 0x04000982 RID: 2434
				private static readonly IntPtr NativeFieldInfoPtr_FixedElementField;

				// Token: 0x04000983 RID: 2435
				[FieldOffset(0)]
				public float FixedElementField;
			}
		}

		// Token: 0x02000117 RID: 279
		[StructLayout(2)]
		public struct Hammersley2dSeq32
		{
			// Token: 0x06000D2D RID: 3373 RVA: 0x0003E222 File Offset: 0x0003C422
			// Note: this type is marked as 'beforefieldinit'.
			static Hammersley2dSeq32()
			{
				Il2CppClassPointerStore<Hammersley.Hammersley2dSeq32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Hammersley>.NativeClassPtr, "Hammersley2dSeq32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq32>.NativeClassPtr);
				Hammersley.Hammersley2dSeq32.NativeFieldInfoPtr_hammersley2dSeq32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq32>.NativeClassPtr, "hammersley2dSeq32");
			}

			// Token: 0x06000D2E RID: 3374 RVA: 0x0003E256 File Offset: 0x0003C456
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq32>.NativeClassPtr, ref this));
			}

			// Token: 0x04000984 RID: 2436
			private static readonly IntPtr NativeFieldInfoPtr_hammersley2dSeq32;

			// Token: 0x04000985 RID: 2437
			[FieldOffset(0)]
			public Hammersley.Hammersley2dSeq32._hammersley2dSeq32_e__FixedBuffer hammersley2dSeq32;

			// Token: 0x02000118 RID: 280
			[ObfuscatedName("UnityEngine.Rendering.Hammersley/Hammersley2dSeq32/<hammersley2dSeq32>e__FixedBuffer")]
			[StructLayout(2)]
			public struct _hammersley2dSeq32_e__FixedBuffer
			{
				// Token: 0x06000D2F RID: 3375 RVA: 0x0003E268 File Offset: 0x0003C468
				// Note: this type is marked as 'beforefieldinit'.
				static _hammersley2dSeq32_e__FixedBuffer()
				{
					Il2CppClassPointerStore<Hammersley.Hammersley2dSeq32._hammersley2dSeq32_e__FixedBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq32>.NativeClassPtr, "<hammersley2dSeq32>e__FixedBuffer");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq32._hammersley2dSeq32_e__FixedBuffer>.NativeClassPtr);
					Hammersley.Hammersley2dSeq32._hammersley2dSeq32_e__FixedBuffer.NativeFieldInfoPtr_FixedElementField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq32._hammersley2dSeq32_e__FixedBuffer>.NativeClassPtr, "FixedElementField");
				}

				// Token: 0x06000D30 RID: 3376 RVA: 0x0003E29C File Offset: 0x0003C49C
				public Object BoxIl2CppObject()
				{
					return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq32._hammersley2dSeq32_e__FixedBuffer>.NativeClassPtr, ref this));
				}

				// Token: 0x04000986 RID: 2438
				private static readonly IntPtr NativeFieldInfoPtr_FixedElementField;

				// Token: 0x04000987 RID: 2439
				[FieldOffset(0)]
				public float FixedElementField;
			}
		}

		// Token: 0x02000119 RID: 281
		[StructLayout(2)]
		public struct Hammersley2dSeq64
		{
			// Token: 0x06000D31 RID: 3377 RVA: 0x0003E2AE File Offset: 0x0003C4AE
			// Note: this type is marked as 'beforefieldinit'.
			static Hammersley2dSeq64()
			{
				Il2CppClassPointerStore<Hammersley.Hammersley2dSeq64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Hammersley>.NativeClassPtr, "Hammersley2dSeq64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq64>.NativeClassPtr);
				Hammersley.Hammersley2dSeq64.NativeFieldInfoPtr_hammersley2dSeq64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq64>.NativeClassPtr, "hammersley2dSeq64");
			}

			// Token: 0x06000D32 RID: 3378 RVA: 0x0003E2E2 File Offset: 0x0003C4E2
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq64>.NativeClassPtr, ref this));
			}

			// Token: 0x04000988 RID: 2440
			private static readonly IntPtr NativeFieldInfoPtr_hammersley2dSeq64;

			// Token: 0x04000989 RID: 2441
			[FieldOffset(0)]
			public Hammersley.Hammersley2dSeq64._hammersley2dSeq64_e__FixedBuffer hammersley2dSeq64;

			// Token: 0x0200011A RID: 282
			[ObfuscatedName("UnityEngine.Rendering.Hammersley/Hammersley2dSeq64/<hammersley2dSeq64>e__FixedBuffer")]
			[StructLayout(2)]
			public struct _hammersley2dSeq64_e__FixedBuffer
			{
				// Token: 0x06000D33 RID: 3379 RVA: 0x0003E2F4 File Offset: 0x0003C4F4
				// Note: this type is marked as 'beforefieldinit'.
				static _hammersley2dSeq64_e__FixedBuffer()
				{
					Il2CppClassPointerStore<Hammersley.Hammersley2dSeq64._hammersley2dSeq64_e__FixedBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq64>.NativeClassPtr, "<hammersley2dSeq64>e__FixedBuffer");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq64._hammersley2dSeq64_e__FixedBuffer>.NativeClassPtr);
					Hammersley.Hammersley2dSeq64._hammersley2dSeq64_e__FixedBuffer.NativeFieldInfoPtr_FixedElementField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq64._hammersley2dSeq64_e__FixedBuffer>.NativeClassPtr, "FixedElementField");
				}

				// Token: 0x06000D34 RID: 3380 RVA: 0x0003E328 File Offset: 0x0003C528
				public Object BoxIl2CppObject()
				{
					return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq64._hammersley2dSeq64_e__FixedBuffer>.NativeClassPtr, ref this));
				}

				// Token: 0x0400098A RID: 2442
				private static readonly IntPtr NativeFieldInfoPtr_FixedElementField;

				// Token: 0x0400098B RID: 2443
				[FieldOffset(0)]
				public float FixedElementField;
			}
		}

		// Token: 0x0200011B RID: 283
		[StructLayout(2)]
		public struct Hammersley2dSeq256
		{
			// Token: 0x06000D35 RID: 3381 RVA: 0x0003E33A File Offset: 0x0003C53A
			// Note: this type is marked as 'beforefieldinit'.
			static Hammersley2dSeq256()
			{
				Il2CppClassPointerStore<Hammersley.Hammersley2dSeq256>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Hammersley>.NativeClassPtr, "Hammersley2dSeq256");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq256>.NativeClassPtr);
				Hammersley.Hammersley2dSeq256.NativeFieldInfoPtr_hammersley2dSeq256 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq256>.NativeClassPtr, "hammersley2dSeq256");
			}

			// Token: 0x06000D36 RID: 3382 RVA: 0x0003E36E File Offset: 0x0003C56E
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq256>.NativeClassPtr, ref this));
			}

			// Token: 0x0400098C RID: 2444
			private static readonly IntPtr NativeFieldInfoPtr_hammersley2dSeq256;

			// Token: 0x0400098D RID: 2445
			[FieldOffset(0)]
			public Hammersley.Hammersley2dSeq256._hammersley2dSeq256_e__FixedBuffer hammersley2dSeq256;

			// Token: 0x0200011C RID: 284
			[ObfuscatedName("UnityEngine.Rendering.Hammersley/Hammersley2dSeq256/<hammersley2dSeq256>e__FixedBuffer")]
			[StructLayout(2)]
			public struct _hammersley2dSeq256_e__FixedBuffer
			{
				// Token: 0x06000D37 RID: 3383 RVA: 0x0003E380 File Offset: 0x0003C580
				// Note: this type is marked as 'beforefieldinit'.
				static _hammersley2dSeq256_e__FixedBuffer()
				{
					Il2CppClassPointerStore<Hammersley.Hammersley2dSeq256._hammersley2dSeq256_e__FixedBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq256>.NativeClassPtr, "<hammersley2dSeq256>e__FixedBuffer");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq256._hammersley2dSeq256_e__FixedBuffer>.NativeClassPtr);
					Hammersley.Hammersley2dSeq256._hammersley2dSeq256_e__FixedBuffer.NativeFieldInfoPtr_FixedElementField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq256._hammersley2dSeq256_e__FixedBuffer>.NativeClassPtr, "FixedElementField");
				}

				// Token: 0x06000D38 RID: 3384 RVA: 0x0003E3B4 File Offset: 0x0003C5B4
				public Object BoxIl2CppObject()
				{
					return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Hammersley.Hammersley2dSeq256._hammersley2dSeq256_e__FixedBuffer>.NativeClassPtr, ref this));
				}

				// Token: 0x0400098E RID: 2446
				private static readonly IntPtr NativeFieldInfoPtr_FixedElementField;

				// Token: 0x0400098F RID: 2447
				[FieldOffset(0)]
				public float FixedElementField;
			}
		}
	}
}
