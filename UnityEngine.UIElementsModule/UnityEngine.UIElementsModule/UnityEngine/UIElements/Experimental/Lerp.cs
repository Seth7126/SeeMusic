using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.Experimental
{
	// Token: 0x0200037B RID: 891
	public static class Lerp : Object
	{
		// Token: 0x0600302E RID: 12334 RVA: 0x000E2358 File Offset: 0x000E0558
		[CallerCount(0)]
		public unsafe static float Interpolate(float start, float end, float ratio)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratio;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lerp.NativeMethodInfoPtr_Interpolate_Public_Static_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600302F RID: 12335 RVA: 0x000E23D4 File Offset: 0x000E05D4
		[CallerCount(0)]
		public unsafe static Color Interpolate(Color start, Color end, float ratio)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratio;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lerp.NativeMethodInfoPtr_Interpolate_Public_Static_Color_Color_Color_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003030 RID: 12336 RVA: 0x000E2450 File Offset: 0x000E0650
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676815, XrefRangeEnd = 676834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StyleValues Interpolate(StyleValues start, StyleValues end, float ratio)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(start));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(end));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratio;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lerp.NativeMethodInfoPtr_Interpolate_Internal_Static_StyleValues_StyleValues_StyleValues_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new StyleValues(intPtr);
		}

		// Token: 0x06003031 RID: 12337 RVA: 0x000E24D8 File Offset: 0x000E06D8
		// Note: this type is marked as 'beforefieldinit'.
		static Lerp()
		{
			Il2CppClassPointerStore<Lerp>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.Experimental", "Lerp");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Lerp>.NativeClassPtr);
			Lerp.NativeMethodInfoPtr_Interpolate_Public_Static_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lerp>.NativeClassPtr, 100668752);
			Lerp.NativeMethodInfoPtr_Interpolate_Public_Static_Color_Color_Color_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lerp>.NativeClassPtr, 100668753);
			Lerp.NativeMethodInfoPtr_Interpolate_Internal_Static_StyleValues_StyleValues_StyleValues_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lerp>.NativeClassPtr, 100668754);
		}

		// Token: 0x06003032 RID: 12338 RVA: 0x000022B4 File Offset: 0x000004B4
		public Lerp(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06003033 RID: 12339 RVA: 0x000E2544 File Offset: 0x000E0744
		public static int Interpolate(int start, int end, float ratio)
		{
			return Mathf.RoundToInt(Mathf.LerpUnclamped((float)start, (float)end, ratio));
		}

		// Token: 0x06003034 RID: 12340 RVA: 0x000E2568 File Offset: 0x000E0768
		public static Rect Interpolate(Rect r1, Rect r2, float ratio)
		{
			return new Rect(Mathf.LerpUnclamped(r1.x, r2.x, ratio), Mathf.LerpUnclamped(r1.y, r2.y, ratio), Mathf.LerpUnclamped(r1.width, r2.width, ratio), Mathf.LerpUnclamped(r1.height, r2.height, ratio));
		}

		// Token: 0x06003035 RID: 12341 RVA: 0x000E25D0 File Offset: 0x000E07D0
		public static Vector2 Interpolate(Vector2 start, Vector2 end, float ratio)
		{
			return Vector2.LerpUnclamped(start, end, ratio);
		}

		// Token: 0x06003036 RID: 12342 RVA: 0x000E25EC File Offset: 0x000E07EC
		public static Vector3 Interpolate(Vector3 start, Vector3 end, float ratio)
		{
			return Vector3.LerpUnclamped(start, end, ratio);
		}

		// Token: 0x06003037 RID: 12343 RVA: 0x000E2608 File Offset: 0x000E0808
		public static Quaternion Interpolate(Quaternion start, Quaternion end, float ratio)
		{
			return Quaternion.SlerpUnclamped(start, end, ratio);
		}

		// Token: 0x04002261 RID: 8801
		private static readonly IntPtr NativeMethodInfoPtr_Interpolate_Public_Static_Single_Single_Single_Single_0;

		// Token: 0x04002262 RID: 8802
		private static readonly IntPtr NativeMethodInfoPtr_Interpolate_Public_Static_Color_Color_Color_Single_0;

		// Token: 0x04002263 RID: 8803
		private static readonly IntPtr NativeMethodInfoPtr_Interpolate_Internal_Static_StyleValues_StyleValues_StyleValues_Single_0;
	}
}
