using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem
{
	// Token: 0x020000C4 RID: 196
	public class AssemblyLoadEventArgs : EventArgs
	{
		// Token: 0x06000860 RID: 2144 RVA: 0x00032828 File Offset: 0x00030A28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1218910, RefRangeEnd = 1218911, XrefRangeStart = 1218897, XrefRangeEnd = 1218910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AssemblyLoadEventArgs(Assembly loadedAssembly)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AssemblyLoadEventArgs>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(loadedAssembly);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyLoadEventArgs.NativeMethodInfoPtr__ctor_Public_Void_Assembly_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x0003288C File Offset: 0x00030A8C
		// Note: this type is marked as 'beforefieldinit'.
		static AssemblyLoadEventArgs()
		{
			Il2CppClassPointerStore<AssemblyLoadEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "AssemblyLoadEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AssemblyLoadEventArgs>.NativeClassPtr);
			AssemblyLoadEventArgs.NativeFieldInfoPtr_field_Private_Assembly_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyLoadEventArgs>.NativeClassPtr, "<LoadedAssembly>k__BackingField");
			AssemblyLoadEventArgs.NativeMethodInfoPtr__ctor_Public_Void_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyLoadEventArgs>.NativeClassPtr, 100664419);
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x000328E4 File Offset: 0x00030AE4
		public AssemblyLoadEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x000328F0 File Offset: 0x00030AF0
		// (set) Token: 0x06000864 RID: 2148 RVA: 0x00032924 File Offset: 0x00030B24
		public unsafe Assembly field_Private_Assembly_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyLoadEventArgs.NativeFieldInfoPtr_field_Private_Assembly_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyLoadEventArgs.NativeFieldInfoPtr_field_Private_Assembly_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000793 RID: 1939
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Assembly_0;

		// Token: 0x04000794 RID: 1940
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Assembly_0;
	}
}
