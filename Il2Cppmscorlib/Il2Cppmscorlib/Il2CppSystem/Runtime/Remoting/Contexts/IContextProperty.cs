using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Runtime.Remoting.Contexts
{
	// Token: 0x02000455 RID: 1109
	public class IContextProperty : Il2CppObjectBase
	{
		// Token: 0x17000C06 RID: 3078
		// (get) Token: 0x06003650 RID: 13904 RVA: 0x0012F23C File Offset: 0x0012D43C
		public unsafe virtual string Name
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IContextProperty.NativeMethodInfoPtr_get_Name_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06003651 RID: 13905 RVA: 0x0012F294 File Offset: 0x0012D494
		[CallerCount(0)]
		public unsafe virtual void Freeze(Context newContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newContext);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IContextProperty.NativeMethodInfoPtr_Freeze_Public_Abstract_Virtual_New_Void_Context_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003652 RID: 13906 RVA: 0x0012F2F8 File Offset: 0x0012D4F8
		[CallerCount(0)]
		public unsafe virtual bool IsNewContextOK(Context newCtx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newCtx);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IContextProperty.NativeMethodInfoPtr_IsNewContextOK_Public_Abstract_Virtual_New_Boolean_Context_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003653 RID: 13907 RVA: 0x0012F36C File Offset: 0x0012D56C
		// Note: this type is marked as 'beforefieldinit'.
		static IContextProperty()
		{
			Il2CppClassPointerStore<IContextProperty>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Contexts", "IContextProperty");
			IContextProperty.NativeMethodInfoPtr_get_Name_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IContextProperty>.NativeClassPtr, 100670910);
			IContextProperty.NativeMethodInfoPtr_Freeze_Public_Abstract_Virtual_New_Void_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IContextProperty>.NativeClassPtr, 100670911);
			IContextProperty.NativeMethodInfoPtr_IsNewContextOK_Public_Abstract_Virtual_New_Boolean_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IContextProperty>.NativeClassPtr, 100670912);
		}

		// Token: 0x06003654 RID: 13908 RVA: 0x000068BA File Offset: 0x00004ABA
		public IContextProperty(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002F22 RID: 12066
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04002F23 RID: 12067
		private static readonly IntPtr NativeMethodInfoPtr_Freeze_Public_Abstract_Virtual_New_Void_Context_0;

		// Token: 0x04002F24 RID: 12068
		private static readonly IntPtr NativeMethodInfoPtr_IsNewContextOK_Public_Abstract_Virtual_New_Boolean_Context_0;
	}
}
