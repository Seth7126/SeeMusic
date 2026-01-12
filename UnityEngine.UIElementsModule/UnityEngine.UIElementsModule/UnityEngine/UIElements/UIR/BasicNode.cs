using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000300 RID: 768
	public class BasicNode<T> : LinkedPoolItem<BasicNode<T>>
	{
		// Token: 0x0600283E RID: 10302 RVA: 0x000BD3F8 File Offset: 0x000BB5F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 665353, RefRangeEnd = 665354, XrefRangeStart = 665351, XrefRangeEnd = 665353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AppendTo(ref BasicNode<T> first)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(first);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(BasicNode<T>.NativeMethodInfoPtr_AppendTo_Public_Void_byref_BasicNode_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				first = ((intPtr4 == 0) ? null : new BasicNode(intPtr4));
			}
		}

		// Token: 0x0600283F RID: 10303 RVA: 0x000BD474 File Offset: 0x000BB674
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 615500, RefRangeEnd = 615507, XrefRangeStart = 615500, XrefRangeEnd = 615507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BasicNode()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BasicNode<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BasicNode<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002840 RID: 10304 RVA: 0x000BD4C0 File Offset: 0x000BB6C0
		// Note: this type is marked as 'beforefieldinit'.
		static BasicNode()
		{
			Il2CppClassPointerStore<BasicNode<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "BasicNode`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BasicNode<T>>.NativeClassPtr);
			BasicNode<T>.NativeFieldInfoPtr_next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BasicNode<T>>.NativeClassPtr, "next");
			BasicNode<T>.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BasicNode<T>>.NativeClassPtr, "data");
			BasicNode<T>.NativeMethodInfoPtr_AppendTo_Public_Void_byref_BasicNode_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BasicNode<T>>.NativeClassPtr, 100667967);
			BasicNode<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BasicNode<T>>.NativeClassPtr, 100667968);
		}

		// Token: 0x06002841 RID: 10305 RVA: 0x000BD57B File Offset: 0x000BB77B
		public BasicNode(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x06002842 RID: 10306 RVA: 0x000BD584 File Offset: 0x000BB784
		// (set) Token: 0x06002843 RID: 10307 RVA: 0x000BD5B8 File Offset: 0x000BB7B8
		public unsafe BasicNode<T> next
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BasicNode<T>.NativeFieldInfoPtr_next);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BasicNode<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BasicNode<T>.NativeFieldInfoPtr_next), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x06002844 RID: 10308 RVA: 0x000BD5E0 File Offset: 0x000BB7E0
		// (set) Token: 0x06002845 RID: 10309 RVA: 0x000BD60C File Offset: 0x000BB80C
		public unsafe T data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BasicNode<T>.NativeFieldInfoPtr_data);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BasicNode<T>.NativeFieldInfoPtr_data);
				Type typeFromHandle = typeof(T);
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

		// Token: 0x04001BF5 RID: 7157
		private static readonly IntPtr NativeFieldInfoPtr_next;

		// Token: 0x04001BF6 RID: 7158
		private static readonly IntPtr NativeFieldInfoPtr_data;

		// Token: 0x04001BF7 RID: 7159
		private static readonly IntPtr NativeMethodInfoPtr_AppendTo_Public_Void_byref_BasicNode_1_T_0;

		// Token: 0x04001BF8 RID: 7160
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
