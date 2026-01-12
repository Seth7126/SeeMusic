using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004EE RID: 1262
	public sealed class BinaryObject : Object
	{
		// Token: 0x06003C8C RID: 15500 RVA: 0x0014D65C File Offset: 0x0014B85C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinaryObject()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BinaryObject>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryObject.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C8D RID: 15501 RVA: 0x0014D6A8 File Offset: 0x0014B8A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1329600, RefRangeEnd = 1329601, XrefRangeStart = 1329600, XrefRangeEnd = 1329600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Set(int objectId, int mapId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref objectId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mapId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryObject.NativeMethodInfoPtr_Set_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C8E RID: 15502 RVA: 0x0014D710 File Offset: 0x0014B910
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1329605, RefRangeEnd = 1329606, XrefRangeStart = 1329601, XrefRangeEnd = 1329605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Write(__BinaryWriter sout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sout);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryObject.NativeMethodInfoPtr_Write_Public_Virtual_Final_New_Void___BinaryWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003C8F RID: 15503 RVA: 0x0014D76C File Offset: 0x0014B96C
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryObject.NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Void___BinaryParser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003C90 RID: 15504 RVA: 0x0014D7C8 File Offset: 0x0014B9C8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dump()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryObject.NativeMethodInfoPtr_Dump_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C91 RID: 15505 RVA: 0x0014D80C File Offset: 0x0014BA0C
		// Note: this type is marked as 'beforefieldinit'.
		static BinaryObject()
		{
			Il2CppClassPointerStore<BinaryObject>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "BinaryObject");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BinaryObject>.NativeClassPtr);
			BinaryObject.NativeFieldInfoPtr_objectId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryObject>.NativeClassPtr, "objectId");
			BinaryObject.NativeFieldInfoPtr_mapId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryObject>.NativeClassPtr, "mapId");
			BinaryObject.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryObject>.NativeClassPtr, 100671636);
			BinaryObject.NativeMethodInfoPtr_Set_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryObject>.NativeClassPtr, 100671637);
			BinaryObject.NativeMethodInfoPtr_Write_Public_Virtual_Final_New_Void___BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryObject>.NativeClassPtr, 100671638);
			BinaryObject.NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Void___BinaryParser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryObject>.NativeClassPtr, 100671639);
			BinaryObject.NativeMethodInfoPtr_Dump_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryObject>.NativeClassPtr, 100671640);
		}

		// Token: 0x06003C92 RID: 15506 RVA: 0x0000215C File Offset: 0x0000035C
		public BinaryObject(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x06003C93 RID: 15507 RVA: 0x0014D8C8 File Offset: 0x0014BAC8
		// (set) Token: 0x06003C94 RID: 15508 RVA: 0x0014D8F0 File Offset: 0x0014BAF0
		public unsafe int objectId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryObject.NativeFieldInfoPtr_objectId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryObject.NativeFieldInfoPtr_objectId)) = value;
			}
		}

		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x06003C95 RID: 15509 RVA: 0x0014D914 File Offset: 0x0014BB14
		// (set) Token: 0x06003C96 RID: 15510 RVA: 0x0014D93C File Offset: 0x0014BB3C
		public unsafe int mapId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryObject.NativeFieldInfoPtr_mapId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryObject.NativeFieldInfoPtr_mapId)) = value;
			}
		}

		// Token: 0x0400339E RID: 13214
		private static readonly IntPtr NativeFieldInfoPtr_objectId;

		// Token: 0x0400339F RID: 13215
		private static readonly IntPtr NativeFieldInfoPtr_mapId;

		// Token: 0x040033A0 RID: 13216
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x040033A1 RID: 13217
		private static readonly IntPtr NativeMethodInfoPtr_Set_Internal_Void_Int32_Int32_0;

		// Token: 0x040033A2 RID: 13218
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Final_New_Void___BinaryWriter_0;

		// Token: 0x040033A3 RID: 13219
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Void___BinaryParser_0;

		// Token: 0x040033A4 RID: 13220
		private static readonly IntPtr NativeMethodInfoPtr_Dump_Public_Void_0;
	}
}
