using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004F2 RID: 1266
	public sealed class BinaryCrossAppDomainString : Object
	{
		// Token: 0x06003CCA RID: 15562 RVA: 0x0014E530 File Offset: 0x0014C730
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinaryCrossAppDomainString()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BinaryCrossAppDomainString>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryCrossAppDomainString.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003CCB RID: 15563 RVA: 0x0014E57C File Offset: 0x0014C77C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1329597, RefRangeEnd = 1329600, XrefRangeStart = 1329597, XrefRangeEnd = 1329600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Read(__BinaryParser input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryCrossAppDomainString.NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Void___BinaryParser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003CCC RID: 15564 RVA: 0x0014E5D8 File Offset: 0x0014C7D8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dump()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryCrossAppDomainString.NativeMethodInfoPtr_Dump_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003CCD RID: 15565 RVA: 0x0014E61C File Offset: 0x0014C81C
		// Note: this type is marked as 'beforefieldinit'.
		static BinaryCrossAppDomainString()
		{
			Il2CppClassPointerStore<BinaryCrossAppDomainString>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "BinaryCrossAppDomainString");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BinaryCrossAppDomainString>.NativeClassPtr);
			BinaryCrossAppDomainString.NativeFieldInfoPtr_objectId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryCrossAppDomainString>.NativeClassPtr, "objectId");
			BinaryCrossAppDomainString.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryCrossAppDomainString>.NativeClassPtr, "value");
			BinaryCrossAppDomainString.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryCrossAppDomainString>.NativeClassPtr, 100671653);
			BinaryCrossAppDomainString.NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Void___BinaryParser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryCrossAppDomainString>.NativeClassPtr, 100671654);
			BinaryCrossAppDomainString.NativeMethodInfoPtr_Dump_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryCrossAppDomainString>.NativeClassPtr, 100671655);
		}

		// Token: 0x06003CCE RID: 15566 RVA: 0x0000215C File Offset: 0x0000035C
		public BinaryCrossAppDomainString(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E26 RID: 3622
		// (get) Token: 0x06003CCF RID: 15567 RVA: 0x0014E6B0 File Offset: 0x0014C8B0
		// (set) Token: 0x06003CD0 RID: 15568 RVA: 0x0014E6D8 File Offset: 0x0014C8D8
		public unsafe int objectId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryCrossAppDomainString.NativeFieldInfoPtr_objectId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryCrossAppDomainString.NativeFieldInfoPtr_objectId)) = value;
			}
		}

		// Token: 0x17000E27 RID: 3623
		// (get) Token: 0x06003CD1 RID: 15569 RVA: 0x0014E6FC File Offset: 0x0014C8FC
		// (set) Token: 0x06003CD2 RID: 15570 RVA: 0x0014E724 File Offset: 0x0014C924
		public unsafe int value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryCrossAppDomainString.NativeFieldInfoPtr_value);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryCrossAppDomainString.NativeFieldInfoPtr_value)) = value;
			}
		}

		// Token: 0x040033C1 RID: 13249
		private static readonly IntPtr NativeFieldInfoPtr_objectId;

		// Token: 0x040033C2 RID: 13250
		private static readonly IntPtr NativeFieldInfoPtr_value;

		// Token: 0x040033C3 RID: 13251
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x040033C4 RID: 13252
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Void___BinaryParser_0;

		// Token: 0x040033C5 RID: 13253
		private static readonly IntPtr NativeMethodInfoPtr_Dump_Public_Void_0;
	}
}
