using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000014 RID: 20
	[Serializable]
	public class CachedPayload<TPayload> : Object
	{
		// Token: 0x060000AB RID: 171 RVA: 0x000055FC File Offset: 0x000037FC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CachedPayload()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CachedPayload<TPayload>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CachedPayload<TPayload>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00005648 File Offset: 0x00003848
		// Note: this type is marked as 'beforefieldinit'.
		static CachedPayload()
		{
			Il2CppClassPointerStore<CachedPayload<TPayload>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "CachedPayload`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TPayload>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CachedPayload<TPayload>>.NativeClassPtr);
			CachedPayload<TPayload>.NativeFieldInfoPtr_TimeOfOccurenceTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CachedPayload<TPayload>>.NativeClassPtr, "TimeOfOccurenceTicks");
			CachedPayload<TPayload>.NativeFieldInfoPtr_Payload = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CachedPayload<TPayload>>.NativeClassPtr, "Payload");
			CachedPayload<TPayload>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CachedPayload<TPayload>>.NativeClassPtr, 100663374);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000022DB File Offset: 0x000004DB
		public CachedPayload(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000AE RID: 174 RVA: 0x000056F0 File Offset: 0x000038F0
		// (set) Token: 0x060000AF RID: 175 RVA: 0x00005718 File Offset: 0x00003918
		public unsafe long TimeOfOccurenceTicks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachedPayload<TPayload>.NativeFieldInfoPtr_TimeOfOccurenceTicks);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachedPayload<TPayload>.NativeFieldInfoPtr_TimeOfOccurenceTicks)) = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x0000573C File Offset: 0x0000393C
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x00005768 File Offset: 0x00003968
		public unsafe TPayload Payload
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachedPayload<TPayload>.NativeFieldInfoPtr_Payload);
				return IL2CPP.PointerToValueGeneric<TPayload>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachedPayload<TPayload>.NativeFieldInfoPtr_Payload);
				Type typeFromHandle = typeof(TPayload);
				if (!typeFromHandle.IsValueType)
				{
					if (!string.Equals(typeFromHandle.FullName, "System.String"))
					{
						IntPtr intPtr4;
						IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
						if (intPtr3 != 0)
						{
							intPtr4 = intPtr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
							{
								IntPtr intPtr5 = intPtr3;
								cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
								return;
							}
						}
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
					}
					else
					{
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
					}
				}
				else
				{
					*intPtr2 = value;
				}
			}
		}

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeFieldInfoPtr_TimeOfOccurenceTicks;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeFieldInfoPtr_Payload;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
