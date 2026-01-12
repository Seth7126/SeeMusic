using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace MakeIt.Numerics
{
	// Token: 0x02000002 RID: 2
	public static class Geometry : global::Il2CppSystem.Object
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(0)]
		public unsafe static float MaxAbsComponent(this Vector3 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Geometry.NativeMethodInfoPtr_MaxAbsComponent_Public_Static_Single_Vector3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020A3 File Offset: 0x000002A3
		// Note: this type is marked as 'beforefieldinit'.
		static Geometry()
		{
			Il2CppClassPointerStore<Geometry>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Core.dll", "MakeIt.Numerics", "Geometry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Geometry>.NativeClassPtr);
			Geometry.NativeMethodInfoPtr_MaxAbsComponent_Public_Static_Single_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Geometry>.NativeClassPtr, 100663297);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020DC File Offset: 0x000002DC
		public Geometry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeMethodInfoPtr_MaxAbsComponent_Public_Static_Single_Vector3_0;
	}
}
