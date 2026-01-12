using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000524 RID: 1316
	public class PropertyAttribute : Attribute
	{
		// Token: 0x06001B4A RID: 6986 RVA: 0x00055678 File Offset: 0x00053878
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PropertyAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PropertyAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertyAttribute.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B4B RID: 6987 RVA: 0x000556C3 File Offset: 0x000538C3
		// Note: this type is marked as 'beforefieldinit'.
		static PropertyAttribute()
		{
			Il2CppClassPointerStore<PropertyAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "PropertyAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PropertyAttribute>.NativeClassPtr);
			PropertyAttribute.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertyAttribute>.NativeClassPtr, 100665233);
		}

		// Token: 0x06001B4C RID: 6988 RVA: 0x000020D4 File Offset: 0x000002D4
		public PropertyAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06001B4D RID: 6989 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x06001B4E RID: 6990 RVA: 0x0000386C File Offset: 0x00001A6C
		public int order
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x0400112B RID: 4395
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
