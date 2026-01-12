using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000108 RID: 264
	[Serializable]
	public sealed class FilmGrainLookupParameter : VolumeParameter<FilmGrainLookup>
	{
		// Token: 0x06000FDF RID: 4063 RVA: 0x00048D4C File Offset: 0x00046F4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734083, XrefRangeEnd = 734086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FilmGrainLookupParameter(FilmGrainLookup value, bool overrideState = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FilmGrainLookupParameter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FilmGrainLookupParameter.NativeMethodInfoPtr__ctor_Public_Void_FilmGrainLookup_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FE0 RID: 4064 RVA: 0x00048DBC File Offset: 0x00046FBC
		// Note: this type is marked as 'beforefieldinit'.
		static FilmGrainLookupParameter()
		{
			Il2CppClassPointerStore<FilmGrainLookupParameter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "FilmGrainLookupParameter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FilmGrainLookupParameter>.NativeClassPtr);
			FilmGrainLookupParameter.NativeMethodInfoPtr__ctor_Public_Void_FilmGrainLookup_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FilmGrainLookupParameter>.NativeClassPtr, 100664847);
		}

		// Token: 0x06000FE1 RID: 4065 RVA: 0x00048DF5 File Offset: 0x00046FF5
		public FilmGrainLookupParameter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000B63 RID: 2915
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_FilmGrainLookup_Boolean_0;
	}
}
