using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace AudioSynthesis.Util
{
	// Token: 0x0200000A RID: 10
	public static class Tables : Object
	{
		// Token: 0x0600002D RID: 45 RVA: 0x00002E64 File Offset: 0x00001064
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123955, XrefRangeEnd = 1123963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<double> CreateCentTable()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tables.NativeMethodInfoPtr_CreateCentTable_Public_Static_Il2CppStructArray_1_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<double>>(intPtr3) : null;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002EAC File Offset: 0x000010AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123963, XrefRangeEnd = 1123971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<double> CreateSemitoneTable()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tables.NativeMethodInfoPtr_CreateSemitoneTable_Public_Static_Il2CppStructArray_1_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<double>>(intPtr3) : null;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002EF4 File Offset: 0x000010F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123971, XrefRangeEnd = 1123975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<float> CreateSustainTable(int size)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tables.NativeMethodInfoPtr_CreateSustainTable_Public_Static_Il2CppStructArray_1_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002F50 File Offset: 0x00001150
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123975, XrefRangeEnd = 1123979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<float> CreateLinearTable(int size)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tables.NativeMethodInfoPtr_CreateLinearTable_Public_Static_Il2CppStructArray_1_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002FAC File Offset: 0x000011AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123979, XrefRangeEnd = 1123987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<float> CreateConcaveTable(int size)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tables.NativeMethodInfoPtr_CreateConcaveTable_Public_Static_Il2CppStructArray_1_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00003008 File Offset: 0x00001208
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123987, XrefRangeEnd = 1123995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<float> CreateConvexTable(int size)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tables.NativeMethodInfoPtr_CreateConvexTable_Public_Static_Il2CppStructArray_1_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00003064 File Offset: 0x00001264
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123995, XrefRangeEnd = 1123999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<float> RemoveDenormals(Il2CppStructArray<float> data)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tables.NativeMethodInfoPtr_RemoveDenormals_Private_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000030C4 File Offset: 0x000012C4
		// Note: this type is marked as 'beforefieldinit'.
		static Tables()
		{
			Il2CppClassPointerStore<Tables>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Util", "Tables");
			Tables.NativeFieldInfoPtr_EnvelopeTables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tables>.NativeClassPtr, "EnvelopeTables");
			Tables.NativeFieldInfoPtr_SemitoneTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tables>.NativeClassPtr, "SemitoneTable");
			Tables.NativeFieldInfoPtr_CentTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tables>.NativeClassPtr, "CentTable");
			Tables.NativeMethodInfoPtr_CreateCentTable_Public_Static_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tables>.NativeClassPtr, 100663320);
			Tables.NativeMethodInfoPtr_CreateSemitoneTable_Public_Static_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tables>.NativeClassPtr, 100663321);
			Tables.NativeMethodInfoPtr_CreateSustainTable_Public_Static_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tables>.NativeClassPtr, 100663322);
			Tables.NativeMethodInfoPtr_CreateLinearTable_Public_Static_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tables>.NativeClassPtr, 100663323);
			Tables.NativeMethodInfoPtr_CreateConcaveTable_Public_Static_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tables>.NativeClassPtr, 100663324);
			Tables.NativeMethodInfoPtr_CreateConvexTable_Public_Static_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tables>.NativeClassPtr, 100663325);
			Tables.NativeMethodInfoPtr_RemoveDenormals_Private_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tables>.NativeClassPtr, 100663326);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x0000245C File Offset: 0x0000065C
		public Tables(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000036 RID: 54 RVA: 0x000031B4 File Offset: 0x000013B4
		// (set) Token: 0x06000037 RID: 55 RVA: 0x000031DF File Offset: 0x000013DF
		public unsafe static Il2CppReferenceArray<Il2CppStructArray<float>> EnvelopeTables
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Tables.NativeFieldInfoPtr_EnvelopeTables, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<float>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Tables.NativeFieldInfoPtr_EnvelopeTables, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000038 RID: 56 RVA: 0x000031F4 File Offset: 0x000013F4
		// (set) Token: 0x06000039 RID: 57 RVA: 0x0000321F File Offset: 0x0000141F
		public unsafe static Il2CppStructArray<double> SemitoneTable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Tables.NativeFieldInfoPtr_SemitoneTable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<double>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Tables.NativeFieldInfoPtr_SemitoneTable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00003234 File Offset: 0x00001434
		// (set) Token: 0x0600003B RID: 59 RVA: 0x0000325F File Offset: 0x0000145F
		public unsafe static Il2CppStructArray<double> CentTable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Tables.NativeFieldInfoPtr_CentTable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<double>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Tables.NativeFieldInfoPtr_CentTable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeFieldInfoPtr_EnvelopeTables;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeFieldInfoPtr_SemitoneTable;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeFieldInfoPtr_CentTable;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeMethodInfoPtr_CreateCentTable_Public_Static_Il2CppStructArray_1_Double_0;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeMethodInfoPtr_CreateSemitoneTable_Public_Static_Il2CppStructArray_1_Double_0;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeMethodInfoPtr_CreateSustainTable_Public_Static_Il2CppStructArray_1_Single_Int32_0;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr_CreateLinearTable_Public_Static_Il2CppStructArray_1_Single_Int32_0;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeMethodInfoPtr_CreateConcaveTable_Public_Static_Il2CppStructArray_1_Single_Int32_0;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeMethodInfoPtr_CreateConvexTable_Public_Static_Il2CppStructArray_1_Single_Int32_0;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr_RemoveDenormals_Private_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0;
	}
}
