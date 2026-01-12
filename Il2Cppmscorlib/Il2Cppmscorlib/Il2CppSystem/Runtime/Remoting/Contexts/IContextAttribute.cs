using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Runtime.Remoting.Activation;

namespace Il2CppSystem.Runtime.Remoting.Contexts
{
	// Token: 0x02000454 RID: 1108
	public class IContextAttribute : Il2CppObjectBase
	{
		// Token: 0x0600364C RID: 13900 RVA: 0x0012F0FC File Offset: 0x0012D2FC
		[CallerCount(0)]
		public unsafe virtual void GetPropertiesForNewContext(IConstructionCallMessage msg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(msg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IContextAttribute.NativeMethodInfoPtr_GetPropertiesForNewContext_Public_Abstract_Virtual_New_Void_IConstructionCallMessage_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600364D RID: 13901 RVA: 0x0012F160 File Offset: 0x0012D360
		[CallerCount(0)]
		public unsafe virtual bool IsContextOK(Context ctx, IConstructionCallMessage msg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctx);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(msg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IContextAttribute.NativeMethodInfoPtr_IsContextOK_Public_Abstract_Virtual_New_Boolean_Context_IConstructionCallMessage_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600364E RID: 13902 RVA: 0x0012F1EC File Offset: 0x0012D3EC
		// Note: this type is marked as 'beforefieldinit'.
		static IContextAttribute()
		{
			Il2CppClassPointerStore<IContextAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Contexts", "IContextAttribute");
			IContextAttribute.NativeMethodInfoPtr_GetPropertiesForNewContext_Public_Abstract_Virtual_New_Void_IConstructionCallMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IContextAttribute>.NativeClassPtr, 100670908);
			IContextAttribute.NativeMethodInfoPtr_IsContextOK_Public_Abstract_Virtual_New_Boolean_Context_IConstructionCallMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IContextAttribute>.NativeClassPtr, 100670909);
		}

		// Token: 0x0600364F RID: 13903 RVA: 0x000068BA File Offset: 0x00004ABA
		public IContextAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002F20 RID: 12064
		private static readonly IntPtr NativeMethodInfoPtr_GetPropertiesForNewContext_Public_Abstract_Virtual_New_Void_IConstructionCallMessage_0;

		// Token: 0x04002F21 RID: 12065
		private static readonly IntPtr NativeMethodInfoPtr_IsContextOK_Public_Abstract_Virtual_New_Boolean_Context_IConstructionCallMessage_0;
	}
}
