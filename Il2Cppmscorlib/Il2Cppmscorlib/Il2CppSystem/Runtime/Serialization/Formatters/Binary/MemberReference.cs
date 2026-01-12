using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004F9 RID: 1273
	public sealed class MemberReference : Object
	{
		// Token: 0x06003D37 RID: 15671 RVA: 0x001501E8 File Offset: 0x0014E3E8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MemberReference()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MemberReference>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberReference.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003D38 RID: 15672 RVA: 0x00150234 File Offset: 0x0014E434
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Set(int idRef)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref idRef;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberReference.NativeMethodInfoPtr_Set_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003D39 RID: 15673 RVA: 0x00150288 File Offset: 0x0014E488
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1329832, RefRangeEnd = 1329833, XrefRangeStart = 1329829, XrefRangeEnd = 1329832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Write(__BinaryWriter sout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sout);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberReference.NativeMethodInfoPtr_Write_Public_Virtual_Final_New_Void___BinaryWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003D3A RID: 15674 RVA: 0x001502E4 File Offset: 0x0014E4E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1329691, RefRangeEnd = 1329693, XrefRangeStart = 1329691, XrefRangeEnd = 1329693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Read(__BinaryParser input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberReference.NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Void___BinaryParser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003D3B RID: 15675 RVA: 0x00150340 File Offset: 0x0014E540
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dump()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberReference.NativeMethodInfoPtr_Dump_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003D3C RID: 15676 RVA: 0x00150384 File Offset: 0x0014E584
		// Note: this type is marked as 'beforefieldinit'.
		static MemberReference()
		{
			Il2CppClassPointerStore<MemberReference>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "MemberReference");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MemberReference>.NativeClassPtr);
			MemberReference.NativeFieldInfoPtr_idRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberReference>.NativeClassPtr, "idRef");
			MemberReference.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberReference>.NativeClassPtr, 100671686);
			MemberReference.NativeMethodInfoPtr_Set_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberReference>.NativeClassPtr, 100671687);
			MemberReference.NativeMethodInfoPtr_Write_Public_Virtual_Final_New_Void___BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberReference>.NativeClassPtr, 100671688);
			MemberReference.NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Void___BinaryParser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberReference>.NativeClassPtr, 100671689);
			MemberReference.NativeMethodInfoPtr_Dump_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberReference>.NativeClassPtr, 100671690);
		}

		// Token: 0x06003D3D RID: 15677 RVA: 0x0000215C File Offset: 0x0000035C
		public MemberReference(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x06003D3E RID: 15678 RVA: 0x0015042C File Offset: 0x0014E62C
		// (set) Token: 0x06003D3F RID: 15679 RVA: 0x00150454 File Offset: 0x0014E654
		public unsafe int idRef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberReference.NativeFieldInfoPtr_idRef);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberReference.NativeFieldInfoPtr_idRef)) = value;
			}
		}

		// Token: 0x04003401 RID: 13313
		private static readonly IntPtr NativeFieldInfoPtr_idRef;

		// Token: 0x04003402 RID: 13314
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04003403 RID: 13315
		private static readonly IntPtr NativeMethodInfoPtr_Set_Internal_Void_Int32_0;

		// Token: 0x04003404 RID: 13316
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Final_New_Void___BinaryWriter_0;

		// Token: 0x04003405 RID: 13317
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Void___BinaryParser_0;

		// Token: 0x04003406 RID: 13318
		private static readonly IntPtr NativeMethodInfoPtr_Dump_Public_Void_0;
	}
}
