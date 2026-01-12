using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Collections;

namespace UnityEngine.Rendering.Universal.Internal
{
	// Token: 0x020001AB RID: 427
	public sealed class BitArray : ValueType
	{
		// Token: 0x06001B5B RID: 7003 RVA: 0x00076DB8 File Offset: 0x00074FB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 742962, XrefRangeEnd = 742965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BitArray(int bitCount, Allocator allocator, NativeArrayOptions options = NativeArrayOptions.ClearMemory)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BitArray>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bitCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allocator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArray.NativeMethodInfoPtr__ctor_Public_Void_Int32_Allocator_NativeArrayOptions_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B5C RID: 7004 RVA: 0x00076E40 File Offset: 0x00075040
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 742965, XrefRangeEnd = 742968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArray.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B5D RID: 7005 RVA: 0x00076E88 File Offset: 0x00075088
		[CallerCount(0)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArray.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B5E RID: 7006 RVA: 0x00076ED0 File Offset: 0x000750D0
		[CallerCount(0)]
		public unsafe bool IsSet(int bitIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bitIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArray.NativeMethodInfoPtr_IsSet_Public_Boolean_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001B5F RID: 7007 RVA: 0x00076F38 File Offset: 0x00075138
		[CallerCount(0)]
		public unsafe void Set(int bitIndex, bool val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bitIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArray.NativeMethodInfoPtr_Set_Public_Void_Int32_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B60 RID: 7008 RVA: 0x00076FA4 File Offset: 0x000751A4
		// Note: this type is marked as 'beforefieldinit'.
		static BitArray()
		{
			Il2CppClassPointerStore<BitArray>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.Internal", "BitArray");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BitArray>.NativeClassPtr);
			BitArray.NativeFieldInfoPtr_m_Mem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BitArray>.NativeClassPtr, "m_Mem");
			BitArray.NativeFieldInfoPtr_m_BitCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BitArray>.NativeClassPtr, "m_BitCount");
			BitArray.NativeFieldInfoPtr_m_IntCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BitArray>.NativeClassPtr, "m_IntCount");
			BitArray.NativeMethodInfoPtr__ctor_Public_Void_Int32_Allocator_NativeArrayOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray>.NativeClassPtr, 100665681);
			BitArray.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray>.NativeClassPtr, 100665682);
			BitArray.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray>.NativeClassPtr, 100665683);
			BitArray.NativeMethodInfoPtr_IsSet_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray>.NativeClassPtr, 100665684);
			BitArray.NativeMethodInfoPtr_Set_Public_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray>.NativeClassPtr, 100665685);
		}

		// Token: 0x06001B61 RID: 7009 RVA: 0x0001105C File Offset: 0x0000F25C
		public BitArray(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001B62 RID: 7010 RVA: 0x00077074 File Offset: 0x00075274
		public BitArray()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BitArray>.NativeClassPtr))
		{
		}

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x06001B63 RID: 7011 RVA: 0x00077088 File Offset: 0x00075288
		// (set) Token: 0x06001B64 RID: 7012 RVA: 0x000770BA File Offset: 0x000752BA
		public NativeArray<uint> m_Mem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitArray.NativeFieldInfoPtr_m_Mem);
				return new NativeArray<uint>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<uint>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitArray.NativeFieldInfoPtr_m_Mem), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<uint>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x06001B65 RID: 7013 RVA: 0x000770F0 File Offset: 0x000752F0
		// (set) Token: 0x06001B66 RID: 7014 RVA: 0x00077118 File Offset: 0x00075318
		public unsafe int m_BitCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitArray.NativeFieldInfoPtr_m_BitCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitArray.NativeFieldInfoPtr_m_BitCount)) = value;
			}
		}

		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x06001B67 RID: 7015 RVA: 0x0007713C File Offset: 0x0007533C
		// (set) Token: 0x06001B68 RID: 7016 RVA: 0x00077164 File Offset: 0x00075364
		public unsafe int m_IntCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitArray.NativeFieldInfoPtr_m_IntCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitArray.NativeFieldInfoPtr_m_IntCount)) = value;
			}
		}

		// Token: 0x04001355 RID: 4949
		private static readonly IntPtr NativeFieldInfoPtr_m_Mem;

		// Token: 0x04001356 RID: 4950
		private static readonly IntPtr NativeFieldInfoPtr_m_BitCount;

		// Token: 0x04001357 RID: 4951
		private static readonly IntPtr NativeFieldInfoPtr_m_IntCount;

		// Token: 0x04001358 RID: 4952
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Allocator_NativeArrayOptions_0;

		// Token: 0x04001359 RID: 4953
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400135A RID: 4954
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x0400135B RID: 4955
		private static readonly IntPtr NativeMethodInfoPtr_IsSet_Public_Boolean_Int32_0;

		// Token: 0x0400135C RID: 4956
		private static readonly IntPtr NativeMethodInfoPtr_Set_Public_Void_Int32_Boolean_0;
	}
}
