using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004F3 RID: 1267
	public sealed class BinaryCrossAppDomainMap : Object
	{
		// Token: 0x06003CD3 RID: 15571 RVA: 0x0014E748 File Offset: 0x0014C948
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinaryCrossAppDomainMap()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BinaryCrossAppDomainMap>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryCrossAppDomainMap.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003CD4 RID: 15572 RVA: 0x0014E794 File Offset: 0x0014C994
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1329691, RefRangeEnd = 1329693, XrefRangeStart = 1329690, XrefRangeEnd = 1329691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Read(__BinaryParser input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryCrossAppDomainMap.NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Void___BinaryParser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003CD5 RID: 15573 RVA: 0x0014E7F0 File Offset: 0x0014C9F0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dump()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryCrossAppDomainMap.NativeMethodInfoPtr_Dump_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003CD6 RID: 15574 RVA: 0x0014E834 File Offset: 0x0014CA34
		// Note: this type is marked as 'beforefieldinit'.
		static BinaryCrossAppDomainMap()
		{
			Il2CppClassPointerStore<BinaryCrossAppDomainMap>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "BinaryCrossAppDomainMap");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BinaryCrossAppDomainMap>.NativeClassPtr);
			BinaryCrossAppDomainMap.NativeFieldInfoPtr_crossAppDomainArrayIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryCrossAppDomainMap>.NativeClassPtr, "crossAppDomainArrayIndex");
			BinaryCrossAppDomainMap.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryCrossAppDomainMap>.NativeClassPtr, 100671656);
			BinaryCrossAppDomainMap.NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Void___BinaryParser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryCrossAppDomainMap>.NativeClassPtr, 100671657);
			BinaryCrossAppDomainMap.NativeMethodInfoPtr_Dump_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryCrossAppDomainMap>.NativeClassPtr, 100671658);
		}

		// Token: 0x06003CD7 RID: 15575 RVA: 0x0000215C File Offset: 0x0000035C
		public BinaryCrossAppDomainMap(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x06003CD8 RID: 15576 RVA: 0x0014E8B4 File Offset: 0x0014CAB4
		// (set) Token: 0x06003CD9 RID: 15577 RVA: 0x0014E8DC File Offset: 0x0014CADC
		public unsafe int crossAppDomainArrayIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryCrossAppDomainMap.NativeFieldInfoPtr_crossAppDomainArrayIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryCrossAppDomainMap.NativeFieldInfoPtr_crossAppDomainArrayIndex)) = value;
			}
		}

		// Token: 0x040033C6 RID: 13254
		private static readonly IntPtr NativeFieldInfoPtr_crossAppDomainArrayIndex;

		// Token: 0x040033C7 RID: 13255
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x040033C8 RID: 13256
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Void___BinaryParser_0;

		// Token: 0x040033C9 RID: 13257
		private static readonly IntPtr NativeMethodInfoPtr_Dump_Public_Void_0;
	}
}
