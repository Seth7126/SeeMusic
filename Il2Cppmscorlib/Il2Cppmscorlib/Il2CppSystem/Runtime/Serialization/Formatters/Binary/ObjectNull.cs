using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004FA RID: 1274
	public sealed class ObjectNull : Object
	{
		// Token: 0x06003D40 RID: 15680 RVA: 0x00150478 File Offset: 0x0014E678
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNull()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectNull>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectNull.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003D41 RID: 15681 RVA: 0x001504C4 File Offset: 0x0014E6C4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetNullCount(int nullCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nullCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectNull.NativeMethodInfoPtr_SetNullCount_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003D42 RID: 15682 RVA: 0x00150518 File Offset: 0x0014E718
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1329839, RefRangeEnd = 1329844, XrefRangeStart = 1329833, XrefRangeEnd = 1329839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Write(__BinaryWriter sout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sout);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectNull.NativeMethodInfoPtr_Write_Public_Virtual_Final_New_Void___BinaryWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003D43 RID: 15683 RVA: 0x00150574 File Offset: 0x0014E774
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1329845, RefRangeEnd = 1329846, XrefRangeStart = 1329844, XrefRangeEnd = 1329845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Read(__BinaryParser input, BinaryHeaderEnum binaryHeaderEnum)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref binaryHeaderEnum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectNull.NativeMethodInfoPtr_Read_Public_Void___BinaryParser_BinaryHeaderEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003D44 RID: 15684 RVA: 0x001505E0 File Offset: 0x0014E7E0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dump()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectNull.NativeMethodInfoPtr_Dump_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003D45 RID: 15685 RVA: 0x00150624 File Offset: 0x0014E824
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNull()
		{
			Il2CppClassPointerStore<ObjectNull>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "ObjectNull");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectNull>.NativeClassPtr);
			ObjectNull.NativeFieldInfoPtr_nullCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectNull>.NativeClassPtr, "nullCount");
			ObjectNull.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectNull>.NativeClassPtr, 100671691);
			ObjectNull.NativeMethodInfoPtr_SetNullCount_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectNull>.NativeClassPtr, 100671692);
			ObjectNull.NativeMethodInfoPtr_Write_Public_Virtual_Final_New_Void___BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectNull>.NativeClassPtr, 100671693);
			ObjectNull.NativeMethodInfoPtr_Read_Public_Void___BinaryParser_BinaryHeaderEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectNull>.NativeClassPtr, 100671694);
			ObjectNull.NativeMethodInfoPtr_Dump_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectNull>.NativeClassPtr, 100671695);
		}

		// Token: 0x06003D46 RID: 15686 RVA: 0x0000215C File Offset: 0x0000035C
		public ObjectNull(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E46 RID: 3654
		// (get) Token: 0x06003D47 RID: 15687 RVA: 0x001506CC File Offset: 0x0014E8CC
		// (set) Token: 0x06003D48 RID: 15688 RVA: 0x001506F4 File Offset: 0x0014E8F4
		public unsafe int nullCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectNull.NativeFieldInfoPtr_nullCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectNull.NativeFieldInfoPtr_nullCount)) = value;
			}
		}

		// Token: 0x04003407 RID: 13319
		private static readonly IntPtr NativeFieldInfoPtr_nullCount;

		// Token: 0x04003408 RID: 13320
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04003409 RID: 13321
		private static readonly IntPtr NativeMethodInfoPtr_SetNullCount_Internal_Void_Int32_0;

		// Token: 0x0400340A RID: 13322
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Final_New_Void___BinaryWriter_0;

		// Token: 0x0400340B RID: 13323
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Void___BinaryParser_BinaryHeaderEnum_0;

		// Token: 0x0400340C RID: 13324
		private static readonly IntPtr NativeMethodInfoPtr_Dump_Public_Void_0;
	}
}
