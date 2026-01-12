using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.Timeline
{
	// Token: 0x02000046 RID: 70
	public class IPropertyCollector : Il2CppObjectBase
	{
		// Token: 0x060003DC RID: 988 RVA: 0x00015594 File Offset: 0x00013794
		[CallerCount(0)]
		public unsafe virtual void PushActiveGameObject(GameObject gameObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPropertyCollector.NativeMethodInfoPtr_PushActiveGameObject_Public_Abstract_Virtual_New_Void_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003DD RID: 989 RVA: 0x000155F8 File Offset: 0x000137F8
		[CallerCount(0)]
		public unsafe virtual void PopActiveGameObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPropertyCollector.NativeMethodInfoPtr_PopActiveGameObject_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00015648 File Offset: 0x00013848
		[CallerCount(0)]
		public unsafe virtual void AddFromClip(AnimationClip clip)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPropertyCollector.NativeMethodInfoPtr_AddFromClip_Public_Abstract_Virtual_New_Void_AnimationClip_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003DF RID: 991 RVA: 0x000156AC File Offset: 0x000138AC
		[CallerCount(0)]
		public unsafe virtual void AddObjectProperties(Object obj, AnimationClip clip)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clip);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPropertyCollector.NativeMethodInfoPtr_AddObjectProperties_Public_Abstract_Virtual_New_Void_Object_AnimationClip_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00015728 File Offset: 0x00013928
		// Note: this type is marked as 'beforefieldinit'.
		static IPropertyCollector()
		{
			Il2CppClassPointerStore<IPropertyCollector>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "IPropertyCollector");
			IPropertyCollector.NativeMethodInfoPtr_PushActiveGameObject_Public_Abstract_Virtual_New_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPropertyCollector>.NativeClassPtr, 100663828);
			IPropertyCollector.NativeMethodInfoPtr_PopActiveGameObject_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPropertyCollector>.NativeClassPtr, 100663829);
			IPropertyCollector.NativeMethodInfoPtr_AddFromClip_Public_Abstract_Virtual_New_Void_AnimationClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPropertyCollector>.NativeClassPtr, 100663830);
			IPropertyCollector.NativeMethodInfoPtr_AddObjectProperties_Public_Abstract_Virtual_New_Void_Object_AnimationClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPropertyCollector>.NativeClassPtr, 100663831);
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x000072E6 File Offset: 0x000054E6
		public IPropertyCollector(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000303 RID: 771
		private static readonly IntPtr NativeMethodInfoPtr_PushActiveGameObject_Public_Abstract_Virtual_New_Void_GameObject_0;

		// Token: 0x04000304 RID: 772
		private static readonly IntPtr NativeMethodInfoPtr_PopActiveGameObject_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000305 RID: 773
		private static readonly IntPtr NativeMethodInfoPtr_AddFromClip_Public_Abstract_Virtual_New_Void_AnimationClip_0;

		// Token: 0x04000306 RID: 774
		private static readonly IntPtr NativeMethodInfoPtr_AddObjectProperties_Public_Abstract_Virtual_New_Void_Object_AnimationClip_0;
	}
}
