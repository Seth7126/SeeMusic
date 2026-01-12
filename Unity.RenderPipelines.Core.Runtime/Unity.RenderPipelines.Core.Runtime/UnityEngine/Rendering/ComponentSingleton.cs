using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x0200007D RID: 125
	public static class ComponentSingleton<TType> : Object where TType : Component
	{
		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000757 RID: 1879 RVA: 0x000223C4 File Offset: 0x000205C4
		public unsafe static TType instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928115, XrefRangeEnd = 928144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentSingleton<TType>.NativeMethodInfoPtr_get_instance_Public_Static_get_TType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TType>(intPtr, false, true);
			}
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00022404 File Offset: 0x00020604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928144, XrefRangeEnd = 928159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Release()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentSingleton<TType>.NativeMethodInfoPtr_Release_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00022438 File Offset: 0x00020638
		// Note: this type is marked as 'beforefieldinit'.
		static ComponentSingleton()
		{
			Il2CppClassPointerStore<ComponentSingleton<TType>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "ComponentSingleton`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TType>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ComponentSingleton<TType>>.NativeClassPtr);
			ComponentSingleton<TType>.NativeFieldInfoPtr_s_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentSingleton<TType>>.NativeClassPtr, "s_Instance");
			ComponentSingleton<TType>.NativeMethodInfoPtr_get_instance_Public_Static_get_TType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentSingleton<TType>>.NativeClassPtr, 100663980);
			ComponentSingleton<TType>.NativeMethodInfoPtr_Release_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentSingleton<TType>>.NativeClassPtr, 100663981);
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public ComponentSingleton(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x000224E0 File Offset: 0x000206E0
		// (set) Token: 0x0600075C RID: 1884 RVA: 0x00022504 File Offset: 0x00020704
		public unsafe static TType s_Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ComponentSingleton<TType>.NativeFieldInfoPtr_s_Instance, (void*)(&intPtr));
				return IL2CPP.PointerToValueGeneric<TType>(intPtr, false, false);
			}
			set
			{
				IntPtr nativeFieldInfoPtr_s_Instance = ComponentSingleton<TType>.NativeFieldInfoPtr_s_Instance;
				ref TType ptr2;
				if (!typeof(TType).IsValueType)
				{
					TType ttype = value;
					if (!(ttype is string))
					{
						ref TType ptr = (ptr2 = IL2CPP.Il2CppObjectBaseToPtr(ttype as Il2CppObjectBase));
						if ((ref ptr) != null)
						{
							ptr2 = ref ptr;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr)))
							{
								ptr2 = IL2CPP.il2cpp_object_unbox(ref ptr);
							}
						}
					}
					else
					{
						ptr2 = IL2CPP.ManagedStringToIl2Cpp(ttype as string);
					}
				}
				else
				{
					ptr2 = ref value;
				}
				IL2CPP.il2cpp_field_static_set_value(nativeFieldInfoPtr_s_Instance, (void*)(&ptr2));
			}
		}

		// Token: 0x0400052C RID: 1324
		private static readonly IntPtr NativeFieldInfoPtr_s_Instance;

		// Token: 0x0400052D RID: 1325
		private static readonly IntPtr NativeMethodInfoPtr_get_instance_Public_Static_get_TType_0;

		// Token: 0x0400052E RID: 1326
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Static_Void_0;
	}
}
