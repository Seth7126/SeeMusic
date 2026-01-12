using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000065 RID: 101
	public static class ProjectionUtils : Object
	{
		// Token: 0x060004E4 RID: 1252 RVA: 0x00018634 File Offset: 0x00016834
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 624810, RefRangeEnd = 624811, XrefRangeStart = 624810, XrefRangeEnd = 624810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Matrix4x4 Ortho(float left, float right, float bottom, float top, float near, float far)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref left;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bottom;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref top;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref near;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref far;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProjectionUtils.NativeMethodInfoPtr_Ortho_Public_Static_Matrix4x4_Single_Single_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x000186E6 File Offset: 0x000168E6
		// Note: this type is marked as 'beforefieldinit'.
		static ProjectionUtils()
		{
			Il2CppClassPointerStore<ProjectionUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ProjectionUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProjectionUtils>.NativeClassPtr);
			ProjectionUtils.NativeMethodInfoPtr_Ortho_Public_Static_Matrix4x4_Single_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProjectionUtils>.NativeClassPtr, 100663857);
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x000022B4 File Offset: 0x000004B4
		public ProjectionUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000372 RID: 882
		private static readonly IntPtr NativeMethodInfoPtr_Ortho_Public_Static_Matrix4x4_Single_Single_Single_Single_Single_Single_0;
	}
}
