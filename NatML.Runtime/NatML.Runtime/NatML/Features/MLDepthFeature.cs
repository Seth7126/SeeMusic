using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using NatML.Types;
using UnityEngine;

namespace NatML.Features
{
	// Token: 0x02000034 RID: 52
	public class MLDepthFeature : MLFeature
	{
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600026E RID: 622 RVA: 0x0000D9FC File Offset: 0x0000BBFC
		public unsafe int width
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121882, XrefRangeEnd = 1121885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLDepthFeature.NativeMethodInfoPtr_get_width_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600026F RID: 623 RVA: 0x0000DA4C File Offset: 0x0000BC4C
		public unsafe int height
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121885, XrefRangeEnd = 1121888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLDepthFeature.NativeMethodInfoPtr_get_height_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000DA9C File Offset: 0x0000BC9C
		[CallerCount(0)]
		public unsafe virtual float Sample(Vector2 point)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref point;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MLDepthFeature.NativeMethodInfoPtr_Sample_Public_Abstract_Virtual_New_Single_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000DB0C File Offset: 0x0000BD0C
		[CallerCount(0)]
		public unsafe virtual Vector3 Unproject(Vector2 point)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref point;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MLDepthFeature.NativeMethodInfoPtr_Unproject_Public_Abstract_Virtual_New_Vector3_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000DB7C File Offset: 0x0000BD7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121888, XrefRangeEnd = 1121901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLDepthFeature(int width, int height)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLDepthFeature>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLDepthFeature.NativeMethodInfoPtr__ctor_Protected_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000DBEC File Offset: 0x0000BDEC
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLDepthFeature(MLImageType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLDepthFeature>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLDepthFeature.NativeMethodInfoPtr__ctor_Protected_Void_MLImageType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000DC50 File Offset: 0x0000BE50
		[CallerCount(0)]
		public unsafe virtual Vector3 TransformPoint(Vector2 point)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref point;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MLDepthFeature.NativeMethodInfoPtr_TransformPoint_Public_Virtual_New_Vector3_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000DCC0 File Offset: 0x0000BEC0
		[CallerCount(0)]
		public unsafe virtual Vector3 ViewportToWorldPoint(Vector2 point)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref point;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MLDepthFeature.NativeMethodInfoPtr_ViewportToWorldPoint_Public_Virtual_New_Vector3_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000DD30 File Offset: 0x0000BF30
		// Note: this type is marked as 'beforefieldinit'.
		static MLDepthFeature()
		{
			Il2CppClassPointerStore<MLDepthFeature>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.Features", "MLDepthFeature");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLDepthFeature>.NativeClassPtr);
			MLDepthFeature.NativeMethodInfoPtr_get_width_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLDepthFeature>.NativeClassPtr, 100663552);
			MLDepthFeature.NativeMethodInfoPtr_get_height_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLDepthFeature>.NativeClassPtr, 100663553);
			MLDepthFeature.NativeMethodInfoPtr_Sample_Public_Abstract_Virtual_New_Single_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLDepthFeature>.NativeClassPtr, 100663554);
			MLDepthFeature.NativeMethodInfoPtr_Unproject_Public_Abstract_Virtual_New_Vector3_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLDepthFeature>.NativeClassPtr, 100663555);
			MLDepthFeature.NativeMethodInfoPtr__ctor_Protected_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLDepthFeature>.NativeClassPtr, 100663556);
			MLDepthFeature.NativeMethodInfoPtr__ctor_Protected_Void_MLImageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLDepthFeature>.NativeClassPtr, 100663557);
			MLDepthFeature.NativeMethodInfoPtr_TransformPoint_Public_Virtual_New_Vector3_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLDepthFeature>.NativeClassPtr, 100663558);
			MLDepthFeature.NativeMethodInfoPtr_ViewportToWorldPoint_Public_Virtual_New_Vector3_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLDepthFeature>.NativeClassPtr, 100663559);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000BB9B File Offset: 0x00009D9B
		public MLDepthFeature(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000183 RID: 387
		private static readonly IntPtr NativeMethodInfoPtr_get_width_Public_get_Int32_0;

		// Token: 0x04000184 RID: 388
		private static readonly IntPtr NativeMethodInfoPtr_get_height_Public_get_Int32_0;

		// Token: 0x04000185 RID: 389
		private static readonly IntPtr NativeMethodInfoPtr_Sample_Public_Abstract_Virtual_New_Single_Vector2_0;

		// Token: 0x04000186 RID: 390
		private static readonly IntPtr NativeMethodInfoPtr_Unproject_Public_Abstract_Virtual_New_Vector3_Vector2_0;

		// Token: 0x04000187 RID: 391
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_Int32_Int32_0;

		// Token: 0x04000188 RID: 392
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_MLImageType_0;

		// Token: 0x04000189 RID: 393
		private static readonly IntPtr NativeMethodInfoPtr_TransformPoint_Public_Virtual_New_Vector3_Vector2_0;

		// Token: 0x0400018A RID: 394
		private static readonly IntPtr NativeMethodInfoPtr_ViewportToWorldPoint_Public_Virtual_New_Vector3_Vector2_0;
	}
}
