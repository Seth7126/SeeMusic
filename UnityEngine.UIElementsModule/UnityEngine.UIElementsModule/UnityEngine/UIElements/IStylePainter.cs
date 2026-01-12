using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200007B RID: 123
	public class IStylePainter : Il2CppObjectBase
	{
		// Token: 0x0600053A RID: 1338 RVA: 0x00019DD0 File Offset: 0x00017FD0
		[CallerCount(0)]
		public unsafe virtual void DrawText(MeshGenerationContextUtils.TextParams textParams, ITextHandle handle, float pixelsPerPoint)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(textParams));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handle);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelsPerPoint;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStylePainter.NativeMethodInfoPtr_DrawText_Public_Abstract_Virtual_New_Void_TextParams_ITextHandle_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x00019E64 File Offset: 0x00018064
		[CallerCount(0)]
		public unsafe virtual void DrawRectangle(MeshGenerationContextUtils.RectangleParams rectParams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(rectParams));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStylePainter.NativeMethodInfoPtr_DrawRectangle_Public_Abstract_Virtual_New_Void_RectangleParams_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00019ED0 File Offset: 0x000180D0
		[CallerCount(0)]
		public unsafe virtual void DrawImmediate(Action callback, bool cullingEnabled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cullingEnabled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStylePainter.NativeMethodInfoPtr_DrawImmediate_Public_Abstract_Virtual_New_Void_Action_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x00019F48 File Offset: 0x00018148
		// Note: this type is marked as 'beforefieldinit'.
		static IStylePainter()
		{
			Il2CppClassPointerStore<IStylePainter>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IStylePainter");
			IStylePainter.NativeMethodInfoPtr_DrawText_Public_Abstract_Virtual_New_Void_TextParams_ITextHandle_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStylePainter>.NativeClassPtr, 100663896);
			IStylePainter.NativeMethodInfoPtr_DrawRectangle_Public_Abstract_Virtual_New_Void_RectangleParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStylePainter>.NativeClassPtr, 100663897);
			IStylePainter.NativeMethodInfoPtr_DrawImmediate_Public_Abstract_Virtual_New_Void_Action_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStylePainter>.NativeClassPtr, 100663898);
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IStylePainter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040003E6 RID: 998
		private static readonly IntPtr NativeMethodInfoPtr_DrawText_Public_Abstract_Virtual_New_Void_TextParams_ITextHandle_Single_0;

		// Token: 0x040003E7 RID: 999
		private static readonly IntPtr NativeMethodInfoPtr_DrawRectangle_Public_Abstract_Virtual_New_Void_RectangleParams_0;

		// Token: 0x040003E8 RID: 1000
		private static readonly IntPtr NativeMethodInfoPtr_DrawImmediate_Public_Abstract_Virtual_New_Void_Action_Boolean_0;
	}
}
