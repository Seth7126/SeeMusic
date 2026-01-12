using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.SceneManagement
{
	// Token: 0x0200075D RID: 1885
	[Serializable]
	[StructLayout(2)]
	public struct LoadSceneParameters
	{
		// Token: 0x06002801 RID: 10241 RVA: 0x0007FFDC File Offset: 0x0007E1DC
		[CallerCount(0)]
		public unsafe LoadSceneParameters(LoadSceneMode mode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LoadSceneParameters.NativeMethodInfoPtr__ctor_Public_Void_LoadSceneMode_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002802 RID: 10242 RVA: 0x00080024 File Offset: 0x0007E224
		// Note: this type is marked as 'beforefieldinit'.
		static LoadSceneParameters()
		{
			Il2CppClassPointerStore<LoadSceneParameters>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.SceneManagement", "LoadSceneParameters");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LoadSceneParameters>.NativeClassPtr);
			LoadSceneParameters.NativeFieldInfoPtr_m_LoadSceneMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LoadSceneParameters>.NativeClassPtr, "m_LoadSceneMode");
			LoadSceneParameters.NativeFieldInfoPtr_m_LocalPhysicsMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LoadSceneParameters>.NativeClassPtr, "m_LocalPhysicsMode");
			LoadSceneParameters.NativeMethodInfoPtr__ctor_Public_Void_LoadSceneMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LoadSceneParameters>.NativeClassPtr, 100666262);
		}

		// Token: 0x06002803 RID: 10243 RVA: 0x00080090 File Offset: 0x0007E290
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LoadSceneParameters>.NativeClassPtr, ref this));
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x06002804 RID: 10244 RVA: 0x000800A4 File Offset: 0x0007E2A4
		// (set) Token: 0x06002805 RID: 10245 RVA: 0x000800BC File Offset: 0x0007E2BC
		public LoadSceneMode loadSceneMode
		{
			get
			{
				return this.m_LoadSceneMode;
			}
			set
			{
				this.m_LoadSceneMode = value;
			}
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x06002806 RID: 10246 RVA: 0x000800C8 File Offset: 0x0007E2C8
		// (set) Token: 0x06002807 RID: 10247 RVA: 0x000800E0 File Offset: 0x0007E2E0
		public LocalPhysicsMode localPhysicsMode
		{
			get
			{
				return this.m_LocalPhysicsMode;
			}
			set
			{
				this.m_LocalPhysicsMode = value;
			}
		}

		// Token: 0x04001815 RID: 6165
		private static readonly IntPtr NativeFieldInfoPtr_m_LoadSceneMode;

		// Token: 0x04001816 RID: 6166
		private static readonly IntPtr NativeFieldInfoPtr_m_LocalPhysicsMode;

		// Token: 0x04001817 RID: 6167
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_LoadSceneMode_0;

		// Token: 0x04001818 RID: 6168
		[FieldOffset(0)]
		public LoadSceneMode m_LoadSceneMode;

		// Token: 0x04001819 RID: 6169
		[FieldOffset(4)]
		public LocalPhysicsMode m_LocalPhysicsMode;
	}
}
