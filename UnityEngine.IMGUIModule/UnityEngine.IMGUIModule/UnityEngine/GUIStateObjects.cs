using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x02000047 RID: 71
	public class GUIStateObjects : Object
	{
		// Token: 0x060003F4 RID: 1012 RVA: 0x00012784 File Offset: 0x00010984
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1087935, RefRangeEnd = 1087937, XrefRangeStart = 1087920, XrefRangeEnd = 1087935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object GetStateObject(Type t, int controlID)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref controlID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUIStateObjects.NativeMethodInfoPtr_GetStateObject_Internal_Static_Object_Type_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x000127F8 File Offset: 0x000109F8
		// Note: this type is marked as 'beforefieldinit'.
		static GUIStateObjects()
		{
			Il2CppClassPointerStore<GUIStateObjects>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.IMGUIModule.dll", "UnityEngine", "GUIStateObjects");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GUIStateObjects>.NativeClassPtr);
			GUIStateObjects.NativeFieldInfoPtr_s_StateCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUIStateObjects>.NativeClassPtr, "s_StateCache");
			GUIStateObjects.NativeMethodInfoPtr_GetStateObject_Internal_Static_Object_Type_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUIStateObjects>.NativeClassPtr, 100663669);
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x000036CA File Offset: 0x000018CA
		public GUIStateObjects(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x00012850 File Offset: 0x00010A50
		// (set) Token: 0x060003F8 RID: 1016 RVA: 0x0001287B File Offset: 0x00010A7B
		public unsafe static Dictionary<int, Object> s_StateCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GUIStateObjects.NativeFieldInfoPtr_s_StateCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUIStateObjects.NativeFieldInfoPtr_s_StateCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x00003D16 File Offset: 0x00001F16
		public static Object QueryStateObject(Type t, int controlID)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00012890 File Offset: 0x00010A90
		public static void Tests_ClearObjects()
		{
			GUIStateObjects.s_StateCache.Clear();
		}

		// Token: 0x0400023A RID: 570
		private static readonly IntPtr NativeFieldInfoPtr_s_StateCache;

		// Token: 0x0400023B RID: 571
		private static readonly IntPtr NativeMethodInfoPtr_GetStateObject_Internal_Static_Object_Type_Int32_0;
	}
}
