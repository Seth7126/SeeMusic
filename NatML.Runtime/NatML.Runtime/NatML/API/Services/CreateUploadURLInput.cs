using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using NatML.API.Types;

namespace NatML.API.Services
{
	// Token: 0x02000062 RID: 98
	public sealed class CreateUploadURLInput : Object
	{
		// Token: 0x060004AC RID: 1196 RVA: 0x000160E4 File Offset: 0x000142E4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CreateUploadURLInput()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CreateUploadURLInput>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CreateUploadURLInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00016130 File Offset: 0x00014330
		// Note: this type is marked as 'beforefieldinit'.
		static CreateUploadURLInput()
		{
			Il2CppClassPointerStore<CreateUploadURLInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Services", "CreateUploadURLInput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CreateUploadURLInput>.NativeClassPtr);
			CreateUploadURLInput.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CreateUploadURLInput>.NativeClassPtr, "name");
			CreateUploadURLInput.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CreateUploadURLInput>.NativeClassPtr, "type");
			CreateUploadURLInput.NativeFieldInfoPtr_key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CreateUploadURLInput>.NativeClassPtr, "key");
			CreateUploadURLInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CreateUploadURLInput>.NativeClassPtr, 100663668);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00002833 File Offset: 0x00000A33
		public CreateUploadURLInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x000161B0 File Offset: 0x000143B0
		// (set) Token: 0x060004B0 RID: 1200 RVA: 0x000161D9 File Offset: 0x000143D9
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreateUploadURLInput.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreateUploadURLInput.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x00016200 File Offset: 0x00014400
		// (set) Token: 0x060004B2 RID: 1202 RVA: 0x00016228 File Offset: 0x00014428
		public unsafe UploadType type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreateUploadURLInput.NativeFieldInfoPtr_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreateUploadURLInput.NativeFieldInfoPtr_type)) = value;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x0001624C File Offset: 0x0001444C
		// (set) Token: 0x060004B4 RID: 1204 RVA: 0x00016275 File Offset: 0x00014475
		public unsafe string key
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreateUploadURLInput.NativeFieldInfoPtr_key);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreateUploadURLInput.NativeFieldInfoPtr_key), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040002E1 RID: 737
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x040002E2 RID: 738
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x040002E3 RID: 739
		private static readonly IntPtr NativeFieldInfoPtr_key;

		// Token: 0x040002E4 RID: 740
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
