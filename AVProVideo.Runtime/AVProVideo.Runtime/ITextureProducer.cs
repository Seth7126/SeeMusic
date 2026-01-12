using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x0200003D RID: 61
	public class ITextureProducer : Il2CppObjectBase
	{
		// Token: 0x060005DD RID: 1501 RVA: 0x0001EDA0 File Offset: 0x0001CFA0
		[CallerCount(0)]
		public unsafe virtual int GetTextureCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextureProducer.NativeMethodInfoPtr_GetTextureCount_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x0001EDFC File Offset: 0x0001CFFC
		[CallerCount(0)]
		public unsafe virtual Texture GetTexture(int index = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextureProducer.NativeMethodInfoPtr_GetTexture_Public_Abstract_Virtual_New_Texture_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x0001EE70 File Offset: 0x0001D070
		[CallerCount(0)]
		public unsafe virtual int GetTextureFrameCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextureProducer.NativeMethodInfoPtr_GetTextureFrameCount_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0001EECC File Offset: 0x0001D0CC
		[CallerCount(0)]
		public unsafe virtual bool SupportsTextureFrameCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextureProducer.NativeMethodInfoPtr_SupportsTextureFrameCount_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0001EF28 File Offset: 0x0001D128
		[CallerCount(0)]
		public unsafe virtual long GetTextureTimeStamp()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextureProducer.NativeMethodInfoPtr_GetTextureTimeStamp_Public_Abstract_Virtual_New_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x0001EF84 File Offset: 0x0001D184
		[CallerCount(0)]
		public unsafe virtual float GetTexturePixelAspectRatio()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextureProducer.NativeMethodInfoPtr_GetTexturePixelAspectRatio_Public_Abstract_Virtual_New_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0001EFE0 File Offset: 0x0001D1E0
		[CallerCount(0)]
		public unsafe virtual bool RequiresVerticalFlip()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextureProducer.NativeMethodInfoPtr_RequiresVerticalFlip_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x0001F03C File Offset: 0x0001D23C
		[CallerCount(0)]
		public unsafe virtual StereoPacking GetTextureStereoPacking()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextureProducer.NativeMethodInfoPtr_GetTextureStereoPacking_Public_Abstract_Virtual_New_StereoPacking_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x0001F098 File Offset: 0x0001D298
		[CallerCount(0)]
		public unsafe virtual TransparencyMode GetTextureTransparency()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextureProducer.NativeMethodInfoPtr_GetTextureTransparency_Public_Abstract_Virtual_New_TransparencyMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0001F0F4 File Offset: 0x0001D2F4
		[CallerCount(0)]
		public unsafe virtual AlphaPacking GetTextureAlphaPacking()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextureProducer.NativeMethodInfoPtr_GetTextureAlphaPacking_Public_Abstract_Virtual_New_AlphaPacking_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0001F150 File Offset: 0x0001D350
		[CallerCount(0)]
		public unsafe virtual Matrix4x4 GetYpCbCrTransform()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextureProducer.NativeMethodInfoPtr_GetYpCbCrTransform_Public_Abstract_Virtual_New_Matrix4x4_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0001F1AC File Offset: 0x0001D3AC
		[CallerCount(0)]
		public unsafe virtual Il2CppStructArray<float> GetAffineTransform()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextureProducer.NativeMethodInfoPtr_GetAffineTransform_Public_Abstract_Virtual_New_Il2CppStructArray_1_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x0001F210 File Offset: 0x0001D410
		[CallerCount(0)]
		public unsafe virtual Matrix4x4 GetTextureMatrix()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextureProducer.NativeMethodInfoPtr_GetTextureMatrix_Public_Abstract_Virtual_New_Matrix4x4_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0001F26C File Offset: 0x0001D46C
		// Note: this type is marked as 'beforefieldinit'.
		static ITextureProducer()
		{
			Il2CppClassPointerStore<ITextureProducer>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "ITextureProducer");
			ITextureProducer.NativeMethodInfoPtr_GetTextureCount_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextureProducer>.NativeClassPtr, 100664049);
			ITextureProducer.NativeMethodInfoPtr_GetTexture_Public_Abstract_Virtual_New_Texture_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextureProducer>.NativeClassPtr, 100664050);
			ITextureProducer.NativeMethodInfoPtr_GetTextureFrameCount_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextureProducer>.NativeClassPtr, 100664051);
			ITextureProducer.NativeMethodInfoPtr_SupportsTextureFrameCount_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextureProducer>.NativeClassPtr, 100664052);
			ITextureProducer.NativeMethodInfoPtr_GetTextureTimeStamp_Public_Abstract_Virtual_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextureProducer>.NativeClassPtr, 100664053);
			ITextureProducer.NativeMethodInfoPtr_GetTexturePixelAspectRatio_Public_Abstract_Virtual_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextureProducer>.NativeClassPtr, 100664054);
			ITextureProducer.NativeMethodInfoPtr_RequiresVerticalFlip_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextureProducer>.NativeClassPtr, 100664055);
			ITextureProducer.NativeMethodInfoPtr_GetTextureStereoPacking_Public_Abstract_Virtual_New_StereoPacking_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextureProducer>.NativeClassPtr, 100664056);
			ITextureProducer.NativeMethodInfoPtr_GetTextureTransparency_Public_Abstract_Virtual_New_TransparencyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextureProducer>.NativeClassPtr, 100664057);
			ITextureProducer.NativeMethodInfoPtr_GetTextureAlphaPacking_Public_Abstract_Virtual_New_AlphaPacking_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextureProducer>.NativeClassPtr, 100664058);
			ITextureProducer.NativeMethodInfoPtr_GetYpCbCrTransform_Public_Abstract_Virtual_New_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextureProducer>.NativeClassPtr, 100664059);
			ITextureProducer.NativeMethodInfoPtr_GetAffineTransform_Public_Abstract_Virtual_New_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextureProducer>.NativeClassPtr, 100664060);
			ITextureProducer.NativeMethodInfoPtr_GetTextureMatrix_Public_Abstract_Virtual_New_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextureProducer>.NativeClassPtr, 100664061);
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x0001BE46 File Offset: 0x0001A046
		public ITextureProducer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004D7 RID: 1239
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureCount_Public_Abstract_Virtual_New_Int32_0;

		// Token: 0x040004D8 RID: 1240
		private static readonly IntPtr NativeMethodInfoPtr_GetTexture_Public_Abstract_Virtual_New_Texture_Int32_0;

		// Token: 0x040004D9 RID: 1241
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureFrameCount_Public_Abstract_Virtual_New_Int32_0;

		// Token: 0x040004DA RID: 1242
		private static readonly IntPtr NativeMethodInfoPtr_SupportsTextureFrameCount_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040004DB RID: 1243
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureTimeStamp_Public_Abstract_Virtual_New_Int64_0;

		// Token: 0x040004DC RID: 1244
		private static readonly IntPtr NativeMethodInfoPtr_GetTexturePixelAspectRatio_Public_Abstract_Virtual_New_Single_0;

		// Token: 0x040004DD RID: 1245
		private static readonly IntPtr NativeMethodInfoPtr_RequiresVerticalFlip_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040004DE RID: 1246
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureStereoPacking_Public_Abstract_Virtual_New_StereoPacking_0;

		// Token: 0x040004DF RID: 1247
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureTransparency_Public_Abstract_Virtual_New_TransparencyMode_0;

		// Token: 0x040004E0 RID: 1248
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureAlphaPacking_Public_Abstract_Virtual_New_AlphaPacking_0;

		// Token: 0x040004E1 RID: 1249
		private static readonly IntPtr NativeMethodInfoPtr_GetYpCbCrTransform_Public_Abstract_Virtual_New_Matrix4x4_0;

		// Token: 0x040004E2 RID: 1250
		private static readonly IntPtr NativeMethodInfoPtr_GetAffineTransform_Public_Abstract_Virtual_New_Il2CppStructArray_1_Single_0;

		// Token: 0x040004E3 RID: 1251
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureMatrix_Public_Abstract_Virtual_New_Matrix4x4_0;
	}
}
