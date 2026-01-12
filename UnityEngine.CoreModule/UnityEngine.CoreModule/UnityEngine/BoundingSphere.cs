using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200015E RID: 350
	[StructLayout(2)]
	public struct BoundingSphere
	{
		// Token: 0x06000642 RID: 1602 RVA: 0x0001448C File Offset: 0x0001268C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 755175, RefRangeEnd = 755177, XrefRangeStart = 755175, XrefRangeEnd = 755175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BoundingSphere(Vector3 pos, float rad)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rad;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BoundingSphere.NativeMethodInfoPtr__ctor_Public_Void_Vector3_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x000144E4 File Offset: 0x000126E4
		// Note: this type is marked as 'beforefieldinit'.
		static BoundingSphere()
		{
			Il2CppClassPointerStore<BoundingSphere>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "BoundingSphere");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BoundingSphere>.NativeClassPtr);
			BoundingSphere.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoundingSphere>.NativeClassPtr, "position");
			BoundingSphere.NativeFieldInfoPtr_radius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoundingSphere>.NativeClassPtr, "radius");
			BoundingSphere.NativeMethodInfoPtr__ctor_Public_Void_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoundingSphere>.NativeClassPtr, 100663712);
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00014550 File Offset: 0x00012750
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<BoundingSphere>.NativeClassPtr, ref this));
		}

		// Token: 0x04000437 RID: 1079
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x04000438 RID: 1080
		private static readonly IntPtr NativeFieldInfoPtr_radius;

		// Token: 0x04000439 RID: 1081
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Vector3_Single_0;

		// Token: 0x0400043A RID: 1082
		[FieldOffset(0)]
		public Vector3 position;

		// Token: 0x0400043B RID: 1083
		[FieldOffset(12)]
		public float radius;
	}
}
