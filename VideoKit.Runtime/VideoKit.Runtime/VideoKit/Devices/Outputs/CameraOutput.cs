using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace VideoKit.Devices.Outputs
{
	// Token: 0x02000062 RID: 98
	public class CameraOutput : Object
	{
		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x00016688 File Offset: 0x00014888
		// (set) Token: 0x06000476 RID: 1142 RVA: 0x000166D4 File Offset: 0x000148D4
		public unsafe CameraImage image
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraOutput.NativeMethodInfoPtr_get_image_Public_get_CameraImage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new CameraImage(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112028, XrefRangeEnd = 1112029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraOutput.NativeMethodInfoPtr_set_image_Protected_set_Void_CameraImage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x00016734 File Offset: 0x00014934
		public unsafe long timestamp
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraOutput.NativeMethodInfoPtr_get_timestamp_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00016784 File Offset: 0x00014984
		[CallerCount(0)]
		public unsafe virtual void Update(CameraImage image)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(image));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CameraOutput.NativeMethodInfoPtr_Update_Public_Abstract_Virtual_New_Void_CameraImage_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x000167F0 File Offset: 0x000149F0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CameraOutput.NativeMethodInfoPtr_Dispose_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00016840 File Offset: 0x00014A40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112029, XrefRangeEnd = 1112033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Action<CameraImage>(CameraOutput output)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(output);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraOutput.NativeMethodInfoPtr_op_Implicit_Public_Static_Action_1_CameraImage_CameraOutput_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action<CameraImage>>(intPtr3) : null;
			}
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x000168A0 File Offset: 0x00014AA0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CameraOutput()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraOutput>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraOutput.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x000168EC File Offset: 0x00014AEC
		// Note: this type is marked as 'beforefieldinit'.
		static CameraOutput()
		{
			Il2CppClassPointerStore<CameraOutput>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Devices.Outputs", "CameraOutput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraOutput>.NativeClassPtr);
			CameraOutput.NativeFieldInfoPtr_field_Private_CameraImage_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraOutput>.NativeClassPtr, "<image>k__BackingField");
			CameraOutput.NativeMethodInfoPtr_get_image_Public_get_CameraImage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraOutput>.NativeClassPtr, 100663752);
			CameraOutput.NativeMethodInfoPtr_set_image_Protected_set_Void_CameraImage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraOutput>.NativeClassPtr, 100663753);
			CameraOutput.NativeMethodInfoPtr_get_timestamp_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraOutput>.NativeClassPtr, 100663754);
			CameraOutput.NativeMethodInfoPtr_Update_Public_Abstract_Virtual_New_Void_CameraImage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraOutput>.NativeClassPtr, 100663755);
			CameraOutput.NativeMethodInfoPtr_Dispose_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraOutput>.NativeClassPtr, 100663756);
			CameraOutput.NativeMethodInfoPtr_op_Implicit_Public_Static_Action_1_CameraImage_CameraOutput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraOutput>.NativeClassPtr, 100663757);
			CameraOutput.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraOutput>.NativeClassPtr, 100663758);
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x000030C0 File Offset: 0x000012C0
		public CameraOutput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x000169BC File Offset: 0x00014BBC
		// (set) Token: 0x0600047F RID: 1151 RVA: 0x000169EE File Offset: 0x00014BEE
		public CameraImage field_Private_CameraImage_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraOutput.NativeFieldInfoPtr_field_Private_CameraImage_0);
				return new CameraImage(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CameraImage>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraOutput.NativeFieldInfoPtr_field_Private_CameraImage_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CameraImage>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04000375 RID: 885
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CameraImage_0;

		// Token: 0x04000376 RID: 886
		private static readonly IntPtr NativeMethodInfoPtr_get_image_Public_get_CameraImage_0;

		// Token: 0x04000377 RID: 887
		private static readonly IntPtr NativeMethodInfoPtr_set_image_Protected_set_Void_CameraImage_0;

		// Token: 0x04000378 RID: 888
		private static readonly IntPtr NativeMethodInfoPtr_get_timestamp_Public_get_Int64_0;

		// Token: 0x04000379 RID: 889
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Abstract_Virtual_New_Void_CameraImage_0;

		// Token: 0x0400037A RID: 890
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_New_Void_0;

		// Token: 0x0400037B RID: 891
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Action_1_CameraImage_CameraOutput_0;

		// Token: 0x0400037C RID: 892
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
