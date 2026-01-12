using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using NatML.API.Types;

namespace NatML.API.Services
{
	// Token: 0x02000057 RID: 87
	public sealed class CreatePredictorInput : Object
	{
		// Token: 0x0600042B RID: 1067 RVA: 0x00014480 File Offset: 0x00012680
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CreatePredictorInput()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CreatePredictorInput>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CreatePredictorInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x000144CC File Offset: 0x000126CC
		// Note: this type is marked as 'beforefieldinit'.
		static CreatePredictorInput()
		{
			Il2CppClassPointerStore<CreatePredictorInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Services", "CreatePredictorInput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CreatePredictorInput>.NativeClassPtr);
			CreatePredictorInput.NativeFieldInfoPtr_tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CreatePredictorInput>.NativeClassPtr, "tag");
			CreatePredictorInput.NativeFieldInfoPtr_description = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CreatePredictorInput>.NativeClassPtr, "description");
			CreatePredictorInput.NativeFieldInfoPtr_access = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CreatePredictorInput>.NativeClassPtr, "access");
			CreatePredictorInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CreatePredictorInput>.NativeClassPtr, 100663650);
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00002833 File Offset: 0x00000A33
		public CreatePredictorInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600042E RID: 1070 RVA: 0x0001454C File Offset: 0x0001274C
		// (set) Token: 0x0600042F RID: 1071 RVA: 0x00014575 File Offset: 0x00012775
		public unsafe string tag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreatePredictorInput.NativeFieldInfoPtr_tag);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreatePredictorInput.NativeFieldInfoPtr_tag), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000430 RID: 1072 RVA: 0x0001459C File Offset: 0x0001279C
		// (set) Token: 0x06000431 RID: 1073 RVA: 0x000145C5 File Offset: 0x000127C5
		public unsafe string description
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreatePredictorInput.NativeFieldInfoPtr_description);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreatePredictorInput.NativeFieldInfoPtr_description), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000432 RID: 1074 RVA: 0x000145EC File Offset: 0x000127EC
		// (set) Token: 0x06000433 RID: 1075 RVA: 0x0001461E File Offset: 0x0001281E
		public Nullable<AccessMode> access
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreatePredictorInput.NativeFieldInfoPtr_access);
				return new Nullable<AccessMode>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<AccessMode>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreatePredictorInput.NativeFieldInfoPtr_access), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<AccessMode>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x040002A4 RID: 676
		private static readonly IntPtr NativeFieldInfoPtr_tag;

		// Token: 0x040002A5 RID: 677
		private static readonly IntPtr NativeFieldInfoPtr_description;

		// Token: 0x040002A6 RID: 678
		private static readonly IntPtr NativeFieldInfoPtr_access;

		// Token: 0x040002A7 RID: 679
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
