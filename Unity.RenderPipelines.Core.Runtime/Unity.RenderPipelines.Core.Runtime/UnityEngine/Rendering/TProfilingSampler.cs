using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering
{
	// Token: 0x020000F5 RID: 245
	public class TProfilingSampler<TEnum> : ProfilingSampler where TEnum : Enum
	{
		// Token: 0x06000B9F RID: 2975 RVA: 0x000373E4 File Offset: 0x000355E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931071, XrefRangeEnd = 931072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TProfilingSampler(string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TProfilingSampler<TEnum>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TProfilingSampler<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x00037448 File Offset: 0x00035648
		// Note: this type is marked as 'beforefieldinit'.
		static TProfilingSampler()
		{
			Il2CppClassPointerStore<TProfilingSampler<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "TProfilingSampler`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
			TProfilingSampler<TEnum>.NativeFieldInfoPtr_samples = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TProfilingSampler<TEnum>>.NativeClassPtr, "samples");
			TProfilingSampler<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TProfilingSampler<TEnum>>.NativeClassPtr, 100664484);
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x000374D1 File Offset: 0x000356D1
		public TProfilingSampler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000BA2 RID: 2978 RVA: 0x000374DC File Offset: 0x000356DC
		// (set) Token: 0x06000BA3 RID: 2979 RVA: 0x00037507 File Offset: 0x00035707
		public unsafe static Dictionary<TEnum, TProfilingSampler<TEnum>> samples
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TProfilingSampler<TEnum>.NativeFieldInfoPtr_samples, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<TEnum, TProfilingSampler<TEnum>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TProfilingSampler<TEnum>.NativeFieldInfoPtr_samples, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000857 RID: 2135
		private static readonly IntPtr NativeFieldInfoPtr_samples;

		// Token: 0x04000858 RID: 2136
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
